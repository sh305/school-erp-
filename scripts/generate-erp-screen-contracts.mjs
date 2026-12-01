import { mkdir, readFile, unlink, writeFile } from "node:fs/promises";
import { dirname, isAbsolute, relative, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import {
  erpModules,
  erpNavigation,
  getErpNavigation,
} from "../src/erpModules.js";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const erpModulesRoot = resolve(root, "backend/SchoolErp.Api/ErpModules");
const modulesOutputRoot = resolve(erpModulesRoot, "Modules");
const generatedOutputRoot = resolve(erpModulesRoot, "Generated");
const registryPath = resolve(
  generatedOutputRoot,
  "ErpScreenEndpointRegistry.g.cs",
);
const manifestPath = resolve(
  generatedOutputRoot,
  ".erp-screen-contracts.manifest.json",
);
const oldAggregatePath = resolve(
  generatedOutputRoot,
  "ScreenContracts.g.cs",
);

function pascalCase(value) {
  return value
    .split(/[^a-zA-Z0-9]+/)
    .filter(Boolean)
    .map((part) => part[0].toUpperCase() + part.slice(1))
    .join("");
}

function csharpString(value) {
  return JSON.stringify(value);
}

function propertyType(field) {
  if (field.type === "number") return "decimal?";
  if (field.type === "date") return "DateTimeOffset?";
  if (field.type === "toggle") return "bool?";
  return "string?";
}

function flattenScreens(groups, includeDashboard = false) {
  return groups.flatMap((group) => {
    const visit = (entries) =>
      entries.flatMap((entry) => [
        ...(entry.id && (includeDashboard || entry.id !== "dashboard") ? [entry] : []),
        ...visit(entry.items ?? []),
        ...visit(entry.children ?? []),
      ]);
    return visit(group.items ?? []);
  });
}

const screens = [...erpModules];
const dashboard = erpNavigation
  .flatMap((group) => group.items ?? [])
  .find((entry) => entry.id === "dashboard");
if (dashboard) screens.unshift(dashboard);

if (new Set(screens.map((screen) => screen.id)).size !== screens.length) {
  throw new Error("ERP screen IDs must be unique before generating backend contracts.");
}

const screenById = new Map(screens.map((screen) => [screen.id, screen]));
const assignedScreens = new Map();
const modules = new Map();

function addModuleScreens(moduleId, folderName, moduleScreens) {
  const moduleEntries = [];
  for (const screen of moduleScreens) {
    const canonicalScreen = screenById.get(screen.id);
    if (!canonicalScreen) {
      throw new Error(`Module '${moduleId}' references unknown screen '${screen.id}'.`);
    }

    const existingModule = assignedScreens.get(screen.id);
    if (existingModule) {
      throw new Error(
        `Screen '${screen.id}' is assigned to both '${existingModule}' and '${moduleId}'.`,
      );
    }

    assignedScreens.set(screen.id, moduleId);
    moduleEntries.push(canonicalScreen);
  }
  modules.set(moduleId, { folderName, screens: moduleEntries });
}

const rootModuleFolders = new Map([
  ["OVERVIEW", ["overview", "Overview"]],
  ["ADMISSIONS & STUDENTS", ["admissions-students", "AdmissionsStudents"]],
  ["LEARNING MANAGEMENT", ["lms", "Lms"]],
  ["HR & PAYROLL", ["hrms", "Hrms"]],
  ["FINANCE", ["finance", "Finance"]],
  ["SCHOOL OPERATIONS", ["school-operations", "SchoolOperations"]],
  ["COMMUNICATION", ["communication", "Communication"]],
  ["REPORTS & ADMIN", ["reports-admin", "ReportsAdmin"]],
]);
const userManagementIds = new Set(
  flattenScreens(getErpNavigation("user-management")).map((screen) => screen.id),
);
const libraryIds = new Set(
  flattenScreens(getErpNavigation("library")).map((screen) => screen.id),
);
const transportIds = new Set(
  flattenScreens(getErpNavigation("transport")).map((screen) => screen.id),
);

for (const group of erpNavigation) {
  const module = rootModuleFolders.get(group.label);
  if (!module) {
    throw new Error(`No backend module folder is configured for '${group.label}'.`);
  }

  let moduleScreens = flattenScreens([group], module[0] === "overview");
  if (module[0] === "school-operations") {
    moduleScreens = moduleScreens.filter(
      (screen) => !libraryIds.has(screen.id) && !transportIds.has(screen.id),
    );
  } else if (module[0] === "reports-admin") {
    moduleScreens = moduleScreens.filter(
      (screen) => !userManagementIds.has(screen.id),
    );
  }
  addModuleScreens(module[0], module[1], moduleScreens);
}

for (const [moduleId, folderName] of [
  ["setup", "Setup"],
  ["user-management", "UserManagement"],
  ["lms", "Lms"],
  ["hrms", "Hrms"],
  ["hostel", "Hostel"],
  ["library", "Library"],
  ["transport", "Transport"],
]) {
  if (modules.has(moduleId)) {
    const existing = modules.get(moduleId);
    const additionalScreens = flattenScreens(getErpNavigation(moduleId))
      .filter((screen) => screen.id !== "dashboard");
    for (const screen of additionalScreens) {
      const currentModule = assignedScreens.get(screen.id);
      if (currentModule === moduleId) continue;
      if (currentModule) {
        throw new Error(
          `Screen '${screen.id}' is assigned to both '${currentModule}' and '${moduleId}'.`,
        );
      }
      assignedScreens.set(screen.id, moduleId);
      existing.screens.push(screenById.get(screen.id));
    }
    continue;
  }

  addModuleScreens(
    moduleId,
    folderName,
    flattenScreens(getErpNavigation(moduleId)).filter(
      (screen) => screen.id !== "dashboard",
    ),
  );
}

const unassignedScreens = screens
  .filter((screen) => !assignedScreens.has(screen.id))
  .map((screen) => screen.id);
if (unassignedScreens.length > 0) {
  throw new Error(`ERP screens have no module folder: ${unassignedScreens.join(", ")}.`);
}

const classNames = screens.map((screen) => `Screen${pascalCase(screen.id)}`);
if (new Set(classNames).size !== classNames.length) {
  throw new Error("ERP screen IDs produce duplicate C# type names.");
}

function screenModel(screen, name) {
  const fieldNames = (screen.fields ?? []).map((field) => pascalCase(field.name));
  if (new Set(fieldNames).size !== fieldNames.length) {
    throw new Error(`Screen '${screen.id}' contains field names that produce duplicate C# properties.`);
  }

  const properties = (screen.fields ?? []).map((field, index) => {
    const propertyName = fieldNames[index];
    if (!propertyName) {
      throw new Error(`Screen '${screen.id}' contains a field without a valid name.`);
    }

    const attributes = [
      `[JsonPropertyName(${csharpString(field.name)})]`,
      `[Display(Name = ${csharpString(field.label)})]`,
    ];
    if (propertyType(field) === "string?") {
      attributes.push("[StringLength(2000)]");
    }
    if (field.required) {
      attributes.push("[Required]");
    }

    return `    ${attributes.join("\n    ")}\n    public ${propertyType(field)} ${propertyName} { get; init; }`;
  });

  return `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the ${screen.label} screen.</summary>
public sealed class ${name} : ErpScreenModel
{
${properties.length ? `${properties.join("\n\n")}\n` : ""}
}`;
}

function screenInterface(screen, name) {
  return `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable

/// <summary>Screen-specific service contract for ${screen.label}.</summary>
public interface I${name}Service : IErpScreenService
{
}`;
}

function screenService(screen, name) {
  return `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen(${csharpString(screen.id)})]
public sealed class ${name}Service(IMongoDatabase database)
    : ErpScreenService<${name}Model>(database, ${csharpString(screen.id)}), I${name}Service
{
}`;
}

function screenEndpoints(screen, name) {
  return `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using Microsoft.AspNetCore.Routing;

public static class ${name}Endpoints
{
    public static void Map(IEndpointRouteBuilder endpoints) =>
        ErpScreenEndpointMapper.MapScreen(
            endpoints,
            ${csharpString(screen.id)},
            typeof(${name}Service));
}`;
}

const generatedFiles = [];
for (const [moduleId, module] of modules) {
  const folder = resolve(modulesOutputRoot, module.folderName);
  for (const screen of module.screens) {
    const name = `Screen${pascalCase(screen.id)}`;
    const screenFolder = resolve(folder, name);
    const files = [
      [`${name}.Model.g.cs`, screenModel(screen, `${name}Model`)],
      [`I${name}Service.g.cs`, screenInterface(screen, name)],
      [`${name}.Service.g.cs`, screenService(screen, name)],
      [`${name}.Endpoints.g.cs`, screenEndpoints(screen, name)],
    ];

    for (const [fileName, contents] of files) {
      const outputPath = resolve(screenFolder, fileName);
      await mkdir(dirname(outputPath), { recursive: true });
      await writeFile(outputPath, contents, "utf8");
      generatedFiles.push(outputPath);
    }
  }
}

const registry = `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using Microsoft.AspNetCore.Routing;

public static class ErpScreenEndpointRegistry
{
    public static void MapAll(IEndpointRouteBuilder endpoints)
    {
${screens.map((screen) => `        Screen${pascalCase(screen.id)}Endpoints.Map(endpoints);`).join("\n")}
    }
}`;
await mkdir(generatedOutputRoot, { recursive: true });
await writeFile(registryPath, registry, "utf8");
generatedFiles.push(registryPath);

async function readPreviousManifest() {
  try {
    const content = await readFile(manifestPath, "utf8");
    const manifest = JSON.parse(content);
    if (!Array.isArray(manifest.files) || manifest.files.some((file) => typeof file !== "string")) {
      throw new Error("The generated ERP contracts manifest has an invalid shape.");
    }
    return manifest.files;
  } catch (error) {
    if (error.code === "ENOENT") return [];
    throw error;
  }
}

async function unlinkIfPresent(path) {
  try {
    await unlink(path);
  } catch (error) {
    if (error.code !== "ENOENT") throw error;
  }
}

const currentFiles = new Set(generatedFiles);
for (const oldFile of await readPreviousManifest()) {
  const absolutePath = resolve(root, oldFile);
  const modulesRelativePath = relative(modulesOutputRoot, absolutePath);
  const generatedRelativePath = relative(generatedOutputRoot, absolutePath);
  const isOwnedPath =
    (!isAbsolute(modulesRelativePath) &&
      modulesRelativePath !== ".." &&
      !modulesRelativePath.startsWith(`..${process.platform === "win32" ? "\\" : "/"}`)) ||
    (!isAbsolute(generatedRelativePath) &&
      generatedRelativePath !== ".." &&
      !generatedRelativePath.startsWith(`..${process.platform === "win32" ? "\\" : "/"}`));
  if (!isOwnedPath) {
    throw new Error(`Refusing to remove a generated file outside the ERP modules folders: '${oldFile}'.`);
  }
  if (!currentFiles.has(absolutePath)) await unlinkIfPresent(absolutePath);
}

await unlinkIfPresent(oldAggregatePath);
const manifestFiles = generatedFiles
  .map((file) => relative(root, file).split("\\").join("/"))
  .sort();
await writeFile(
  manifestPath,
  `${JSON.stringify({ files: manifestFiles }, null, 2)}\n`,
  "utf8",
);

console.log(
  `Generated API, interface, model, and service files for ${screens.length} ERP screens across ${modules.size} module folders.`,
);

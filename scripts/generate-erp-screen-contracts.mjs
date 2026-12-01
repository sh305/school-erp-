import { mkdir, writeFile } from "node:fs/promises";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { erpModules, erpNavigation } from "../src/erpModules.js";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const outputPath = resolve(
  root,
  "backend/SchoolErp.Api/ErpModules/Generated/ScreenContracts.g.cs",
);
const screens = [];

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

  return `/// <summary>Typed fields for the ${screen.label} screen.</summary>
public sealed class ${name} : ErpScreenModel
{
${properties.length ? `${properties.join("\n\n")}\n` : ""}
}`;
}

function screenService(screen, name) {
  const serviceName = `I${name}Service`;
  const implementationName = `${name}Service`;
  return `/// <summary>Screen-specific service contract for ${screen.label}.</summary>
public interface ${serviceName} : IErpScreenService
{
}

[ErpScreen(${csharpString(screen.id)})]
public sealed class ${implementationName}(IMongoDatabase database)
    : ErpScreenService<${name}Model>(database, ${csharpString(screen.id)}), ${serviceName}
{
}`;
}

screens.push(...erpModules);
const dashboard = erpNavigation
  .flatMap((group) => group.items ?? [])
  .find((entry) => entry.id === "dashboard");
if (dashboard) {
  screens.unshift(dashboard);
}

if (new Set(screens.map((screen) => screen.id)).size !== screens.length) {
  throw new Error("ERP screen IDs must be unique before generating backend contracts.");
}

const classNames = screens.map((screen) => `Screen${pascalCase(screen.id)}`);
if (new Set(classNames).size !== classNames.length) {
  throw new Error("ERP screen IDs produce duplicate C# type names.");
}

const generated = `// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MongoDB.Driver;

${screens.map((screen, index) => {
  const name = classNames[index];
  return `${screenModel(screen, `${name}Model`)}

${screenService(screen, name)}`;
}).join("\n\n")}
`;

await mkdir(dirname(outputPath), { recursive: true });
await writeFile(outputPath, generated, "utf8");
console.log(`Generated typed backend contracts for ${screens.length} ERP screens.`);

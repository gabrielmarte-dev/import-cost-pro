# Import Cost Pro

Aplicación web para gestionar órdenes de importación y calcular su costo real puesto en destino mediante el proceso de **landed cost**. El sistema centraliza la información de productos, proveedores, monedas, tasas de cambio, gastos de importación, aranceles e impuestos para obtener el costo importado y el precio de venta sugerido por producto.

## Funcionalidades

- Administración de países, monedas, importadores, proveedores y productos.
- Administración de categorías arancelarias y configuración de impuestos.
- Registro de tasas de cambio con fecha de vigencia.
- Creación y seguimiento de órdenes de importación.
- Registro de productos y gastos asociados a cada orden.
- Cálculo oficial del landed cost por producto.
- Conversión de valores a moneda local.
- Distribución de gastos por valor FOB, peso, volumen o cantidad.
- Consulta del historial y trazabilidad de los cálculos guardados.
- Control del ciclo de vida de las órdenes: abierta, calculada, cerrada o cancelada.

## Tecnologías

- .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- SQL Server
- C# con nullable reference types habilitados
- Bootstrap para la interfaz web

## Estructura del proyecto

La solución está organizada en tres proyectos:

```text
ImportCostPro.Web          Aplicación web MVC, controladores y vistas
ImportCostPro.Application  Servicios, DTOs, ViewModels y reglas de negocio
ImportCostPro.Persistence   Entidades, DbContext, configuraciones y repositorios
```

La lógica de negocio y el cálculo del landed cost se encuentran en la capa `Application`. La capa web se encarga de recibir las solicitudes y presentar las vistas, mientras que `Persistence` gestiona el acceso a SQL Server mediante Entity Framework Core.

## Requisitos previos

- SDK de .NET 9 instalado.
- Una instancia de SQL Server disponible localmente o en un servidor accesible.
- Herramienta de línea de comandos de Entity Framework Core, si se van a ejecutar migraciones desde la terminal.

Puedes comprobar la instalación del SDK con:

```bash
dotnet --version
```

## Configuración

1. Crea una base de datos vacía en SQL Server o utiliza una base de datos a la que el usuario configurado tenga permisos de creación y modificación.
2. Configura la cadena `DefaultConnection` en `ImportCostPro.Web/appsettings.Development.json`.

Ejemplo:

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Server=localhost,1433;Database=ImportCostPro;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=true"
	}
}
```

No guardes contraseñas reales en el repositorio. Para entornos compartidos o productivos, utiliza User Secrets, variables de entorno o la configuración segura de tu plataforma de despliegue.

## Instalación y ejecución

Desde la carpeta raíz del repositorio:

```bash
dotnet restore import-cost-pro.slnx
dotnet build import-cost-pro.slnx
```

Para crear o actualizar el esquema de la base de datos mediante las migraciones existentes:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update \\
	--project ImportCostPro.Persistence/ImportCostPro.Persistence.csproj \\
	--startup-project ImportCostPro.Web/ImportCostPro.Web.csproj
```

Si `dotnet-ef` ya está instalado, ejecuta directamente el comando `database update`. La aplicación registra datos iniciales mediante la configuración de seeds del contexto de persistencia.

Inicia la aplicación con:

```bash
dotnet run --project ImportCostPro.Web/ImportCostPro.Web.csproj
```

Abre en el navegador la URL HTTPS o HTTP que muestre la terminal, normalmente `https://localhost:xxxx`.

## Flujo de uso recomendado

### 1. Configurar datos maestros

Antes de registrar una orden, completa los mantenimientos necesarios:

1. Registra los países de origen.
2. Registra las monedas y marca una moneda local activa.
3. Registra importadores y proveedores.
4. Registra productos y asígnales una categoría arancelaria.
5. Configura las categorías arancelarias, incluyendo sus porcentajes y si aplican impuestos selectivos o ITBIS.
6. Registra una configuración de impuestos activa.
7. Registra las tasas de cambio necesarias hacia la moneda local.

### 2. Crear una orden

Desde **Órdenes de importación**, crea una orden indicando número, importador, proveedor, país de origen, moneda, fecha y modalidad de transporte. La orden se crea inicialmente en estado **Abierta**.

### 3. Agregar productos

En el detalle de la orden, agrega cada producto, su cantidad, precio FOB unitario y margen de ganancia deseado. El precio FOB se registra en el detalle de la orden porque puede variar entre negociaciones.

### 4. Registrar gastos

Registra los gastos asociados a la orden e indica su tipo, moneda, monto y método de distribución. Para calcular el landed cost, la orden debe tener al menos un gasto de **Flete internacional** y uno de **Seguro internacional**.

### 5. Calcular y cerrar

Desde **Cálculo de landed cost**, selecciona una orden abierta y ejecuta el cálculo. Si todas las validaciones son correctas, el resultado oficial queda guardado y la orden pasa a estado **Calculada**. Una orden calculada puede cerrarse; una orden cerrada solo puede consultarse.

## Reglas importantes del cálculo

- Los porcentajes se capturan como valores visibles entre 0 y 100. Por ejemplo, `18` representa `18%` y se calcula como `18 / 100`.
- Si la orden o un gasto está en moneda local, se utiliza una tasa de cambio igual a `1`.
- Para monedas extranjeras se utiliza la tasa activa más reciente cuya fecha de vigencia sea menor o igual a la fecha correspondiente.
- Los gastos se convierten a moneda local antes de distribuirse entre los productos.
- El CIF se compone del FOB local más el flete y el seguro asignados.
- El costo total importado considera FOB, flete, seguro, aranceles, impuestos, tasas aduanales y gastos locales.
- No se puede calcular una orden sin productos, moneda local activa, configuración de impuestos, flete internacional, seguro internacional o tasas de cambio válidas cuando sean necesarias.
- Una orden calculada, cerrada o cancelada no permite modificar sus productos ni sus gastos.
- Los cálculos oficiales conservan los valores utilizados para mantener la trazabilidad histórica aunque después cambien los datos maestros.

## Migraciones

Para crear una nueva migración después de modificar las entidades o configuraciones:

```bash
dotnet ef migrations add NombreDeLaMigracion \\
	--project ImportCostPro.Persistence/ImportCostPro.Persistence.csproj \\
	--startup-project ImportCostPro.Web/ImportCostPro.Web.csproj
```

Después aplica la migración con:

```bash
dotnet ef database update \\
	--project ImportCostPro.Persistence/ImportCostPro.Persistence.csproj \\
	--startup-project ImportCostPro.Web/ImportCostPro.Web.csproj
```

## Licencia

Este proyecto está bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más detalles.
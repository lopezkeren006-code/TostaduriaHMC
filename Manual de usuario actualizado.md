# Manual de usuario
## Sistema de Tostaduría de Café HMC

**Versión del documento:** diciembre de 2026  
**Dirigido a:** administradores y operadores

## 1. Propósito

Este manual explica cómo ingresar al sistema y realizar las tareas habituales de control de entradas de café, producción, empaque, inventario, pagos, gastos y consultas. Los nombres de las opciones pueden variar ligeramente según la versión instalada.

## 2. Acceso al sistema

1. Abra el programa de Tostaduría HMC.
2. Si es el primer uso y no hay usuarios registrados, cree el administrador inicial. Use una contraseña de al menos ocho caracteres.
3. En los usos siguientes, escriba su usuario y contraseña y pulse **INGRESAR**.
4. El menú muestra el usuario activo y su perfil. Para salir, pulse **Cerrar sesión** y confirme.

Si las credenciales no son correctas, vuelva a escribirlas. Si no puede ingresar, solicite al administrador que revise su usuario.

## 3. Navegación y recomendaciones

Use el menú lateral para abrir **Inicio**, **Entrada de Café**, **Producción de Café**, **Empaque de Café**, **Inventario**, **Pagos a trabajadores**, **Gastos/Costos**, **Reportes**, **Cotizaciones**, **Usuarios y respaldos** e **Historial**. Los botones **Atrás** y **Siguiente** recorren las secciones disponibles para su perfil.

El sistema actualiza la información compartida al abrir cada sección. Complete los campos obligatorios y revise fecha, lote, tipo de café, cantidades y persona antes de guardar. Si comienza un registro y cambia de pantalla o cierra el sistema, atienda el aviso de cambios pendientes para guardar o descartar lo capturado.

## 4. Inicio

La pantalla de inicio presenta saldos resumidos de café oro HG y Stock, café tostado y bolsas, junto con cifras de producción y empaque del día. Use estos valores como consulta rápida; abra **Inventario** o **Reportes** para revisar el detalle.

## 5. Flujo de trabajo del café

### 5.1 Registrar una entrada

1. Abra **Entrada de Café**.
2. Pulse **NUEVO / LIMPIAR** para preparar una captura.
3. Complete fecha, tipo de café (HG o Stock, según corresponda), lote, proveedor, libras, destino de entrada y nota si aplica.
4. Pulse **GUARDAR**. El sistema asigna el número de documento y actualiza el inventario de café oro.
5. Para otra entrada, pulse de nuevo **NUEVO / LIMPIAR**.

Puede buscar entradas por documento, fecha, tipo, lote o proveedor. Para eliminar una entrada, selecciónela en la tabla y use **ELIMINAR**; esta acción ajusta el inventario y requiere permiso administrativo.

### 5.2 Registrar producción

1. Abra **Producción de Café**.
2. Seleccione una entrada/lote cuando corresponda y complete los datos solicitados, incluyendo tipo, fecha y cantidades de café oro procesado y café tostado.
3. Registre los detalles de tostado y trabajadores solicitados por la pantalla.
4. Revise los valores y pulse **GUARDAR**. Use **NUEVO / LIMPIAR** para iniciar otro registro.

La producción queda asociada al lote y alimenta los saldos de café tostado usados en las etapas posteriores. Si inicia desde una entrada seleccionada, el sistema puede trasladar esa referencia a la captura de producción.

### 5.3 Registrar empaque

1. Abra **Empaque de Café** y cree una captura nueva.
2. Complete fecha, presentación, producción/lote de origen, cantidad de bolsas y los datos de trabajadores o tiempos que solicite el formulario.
3. Verifique las libras por bolsa y el total calculado.
4. Pulse **GUARDAR**. El empaque descuenta café tostado y actualiza las bolsas disponibles.

Registre cada presentación y tipo de café según la operación real. No repita el guardado de un registro ya confirmado; revise la tabla antes de crear otro.

## 6. Inventario

Abra **Inventario** para consultar existencias calculadas a partir de los movimientos registrados: entradas, producción, empaque y salidas/ajustes disponibles en la pantalla. Revise el tipo de café y las unidades mostradas antes de tomar decisiones. Cuando necesite conservar o compartir una tabla, use la opción de exportación disponible en la sección.

## 7. Cotizaciones

Abra **Cotizaciones** para preparar una cotización con los productos y datos que solicite el formulario. Seleccione los productos, indique cantidades y revise precios y totales antes de guardar o generar el documento. Confirme que la presentación y los datos del cliente estén correctos antes de compartirlo.

## 8. Pagos a trabajadores y gastos/costos

Estas secciones están disponibles únicamente para el administrador.

En **Pagos a trabajadores**, seleccione el trabajador y el período o fecha correspondiente, registre los datos de pago solicitados y guarde. Verifique el importe y la persona antes de confirmar.

En **Gastos/Costos**, registre la fecha, concepto, categoría e importe según los campos disponibles. Consulte la tabla para revisar registros previos. Use información respaldada por comprobantes de la empresa.

## 9. Reportes e historial

En **Reportes**, seleccione el reporte requerido y los filtros de fechas, lote, trabajador u otros criterios ofrecidos. Revise el resultado en pantalla y use **Exportar** cuando necesite guardar una copia.

**Historial** permite consultar registros anteriores. Utilice los filtros o la búsqueda de la pantalla para localizar documentos y confirme el número y la fecha antes de tomar una acción.

## 10. Usuarios y respaldos

Esta sección está reservada al administrador. Úsela para gestionar usuarios y las opciones de respaldo disponibles. Mantenga al menos un usuario administrador activo y resguarde las copias de seguridad en una ubicación aprobada por la empresa. No comparta contraseñas.

## 11. Corrección de errores y cuidado de datos

- Si un dato está mal antes de guardar, corríjalo en el formulario.
- Antes de eliminar un movimiento, confirme que seleccionó el documento correcto. La eliminación puede modificar saldos relacionados y puede requerir administrador.
- Si aparece un mensaje de validación, lea el campo señalado, complételo y vuelva a intentar.
- Si la información parece desactualizada o no se puede abrir una sección, contacte al administrador del sistema para revisar la conexión y la configuración.
- No cierre el programa mientras se muestra una operación en curso. Espere el mensaje de confirmación.

## 12. Perfiles

| Opción | Administrador | Operador |
|---|---:|---:|
| Inicio, entradas, producción, empaque, inventario | Sí | Sí |
| Reportes, cotizaciones e historial | Sí | Sí |
| Pagos a trabajadores y gastos/costos | Sí | No |
| Usuarios y respaldos | Sí | No |
| Eliminación de entradas | Sí | No |

Las autorizaciones concretas pueden depender de la configuración de usuarios y de la versión instalada.

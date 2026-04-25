#### ComisionesApp

Esta es una aplicación web que hice para calcular la comisión que recibe un vendedor según el monto de sus ventas mensuales y el país donde opera, la idea es simple, ingresas el monto, seleccionas el país y la app te dice cuánto te corresponde.



#### Para qué sirve

Un vendedor entra a la aplicación, escribe el total de sus ventas del mes y elige su país de operación, la app aplica automáticamente la tasa correspondiente y muestra el desglose completo del cálculo. Nada más que eso.



Las tasas que maneja actualmente son:

* India aplica un 5%
* Estados Unidos aplica un 8%
* Reino Unido aplica un 10%





#### Cómo correrlo

Necesitas tener instalado .NET 8. luego solo clona el repositorio, entra a la carpeta del proyecto y ejecutas dotnet run y ya. La consola te va a mostrar una URL local, la abres en el navegador y ya puedes usar la aplicación.



#### Cómo está organizado el código

Lo separé en tres capas para mantenerlo ordenado. En Models está la clase que representa los datos del formulario. En Services está toda la lógica, las tasas por país y el cálculo de la comisión. Y en Pages están las vistas de Razor que el usuario ve directamente.



Si en algún momento se necesita agregar un nuevo país, solo hay que añadir una línea en el diccionario de tasas dentro de TasaService.cs y la app lo toma automáticamente sin tocar nada más.



#### Tecnologías

Como lo mensione en el mini SAD, está hecho con ASP.NET Core 8 usando Razor Pages. Para el estilo visual usé Bootstrap 5 directo desde CDN.


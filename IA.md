AI Usage Report — Laboratory 3: API REST
Durante el desarrollo de este laboratorio se utilizó IA como apoyo puntual. A continuación se listan los prompts empleados, en el orden en que se usaron.

Prompts
1. En ASP.NET Core Minimal APIs, cual es la forma recomendada de agrupar endpoints bajo un prefijo comun como "/api" y mantenerlos en un archivo separado del Program.cs?

2. Necesito devolver 406 Not Acceptable cuando el cliente pide un formato que no es valido. como puedo leer el header Accept de una request en Minimal APIs y decidir si respondo en JSON o XML? 

3. Como hago un objeto a XML con XmlSerializer y lo devuelvo como IResult con el Content-Type correcto? Entiendo que las Minimal APIs serializan JSON automáticamente pero no XML.

4. XmlSerializer me lanza una excepcion al serializar una clase con propiedades init. Explicame como ocurre esto y cual es el metodo para corregirlo.

5. Como serializo una List<T> a XML con un elemento raiz estable? Con la lista vacia no me genera un root consistente.

6.En el POST necesito aceptar el body tanto en JSON como en XML según el header Content-Type. Como puedo leerl el body y lo deserializo segun corresponda?

7. Cuales son los "status codes" correctos para una API REST en operaciones POST (crear), GET (leer), DELETE (eliminar) y para cuando no encuentre un recurso?

8. Como agrego una operación de borrado en el repositorio con Entity Framework Core (Remove + SaveChanges) respetando el patrón de repositorio ya existente?



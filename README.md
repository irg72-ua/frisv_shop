# hada-p4

MIEMBROS
- Francisco Torres Esteve (Coordinador)
- Ramón Pastor Abad
- Francisco Navarro Martínez
- Santiago Redonodo de la Rica
- Izan Ruzafa Guijarro
- Vicente Serna Muries

BB.DD
Esta ubicada en el directorio base al igual que el README.md en un fichero llamado BBDD.pdf

DESCRIPCIÓN

FRISV es una tienda online especializada en camisetas de fútbol, tanto actuales como retro. La web ofrece tres formas de conseguir
camisetas: mediante compra directa, participando en subastas o a través de un sistema de cajas sorpresa, donde el usuario 
compra sin saber qué camiseta recibirá.

El catálogo está organizado por equipos, países, años y colores de camiseta.
Los usuarios pueden explorar la web sin registrarse, pero deberán iniciar sesión para comprar, pujar o acceder a su perfil.
Además existirá un historial de compras y pujas accesible para los usuarios registrados.

Los administradores tendrán acceso a la gestión del catálogo, subastas, pedidos y usuarios.

PARTE PÚBLICA

- Ver el catálogo completo de camisetas.
- Filtrar camisetas por equipo, país, año o color.
- Ver detalles de cada camiseta: imagen, descripción, tipo (retro/actual), equipo, etc.
- Ver información sobre el sistema de cajas sorpresa.
- Consultar las subastas activas (sin pujar).
- Usar el buscador para encontrar camisetas concretas.
- Acceder a la página de contacto o preguntas frecuentes.
- Registrarse o iniciar sesión para acceder a más funcionalidades.

LISTADO EN PÚBLICA

- ENCamiseta
- ENCategoria
- ENSubasta
- ENCajaSorpresa
- ENUsuarioPublico
- ENValidación
- ENProveedores

PARTE PRIVADA

Una vez registrado, el usuario podrá:

- Comprar camisetas directamente desde el catálogo.
- Comprar cajas sorpresa.
- Participar en subastas realizando pujas.
- Ver el estado de las subastas en las que participa.
- Consultar su historial de compras y pujas.
- Modificar sus datos personales y dirección de envío.
- Eliminar su cuenta.

Además, los usuarios con rol de administrador podrán:

- Añadir, editar o eliminar camisetas del catálogo.
- Crear y gestionar subastas.
- Gestionar pedidos de usuarios.
- Consultar, editar o eliminar usuarios registrados.
- Ver estadísticas de actividad y ventas.

LISTADO EN PRIVADA

- ENUsuarioRegistrado
- ENPedido
- ENDetallePedido
- ENPuja
- ENEnvio
- ENProveedores (Reutilizado de la parte pública)
- ENSubasta (Reutilizado de la parte pública)
- ENCamiseta (Reutilizado de la parte pública)
- ENCajaSorpresa (Reutilizado de la parte pública)

LISTA DE MEJORAS

-Enlace a redes sociales
-Mapa interactivo con seguimiento del pedido
-Lista de deseos
-Reseñas de las ventas
-Chat de soporte al cliente
-Panel de estadisticas para administradores
-Ranking de usuarios en pujas
-Sistema de logros al realizar compras o pujas
-Foro de camisetas retro
-Sistema de puntos para fidelizar
# hada-p4

MIEMBROS
  - Francisco Torres Esteve (Coordinador)
  - Ramón Pastor Abad
  - Francisco Navarro Martínez
  - Santiago Redonodo de la Rica
  - Izan Ruzafa Guijarro
  - Vicente Serna Muries

BB.DD
  Esta ubicada en el directorio base al igual que el README.md en un fichero llamado BBDD.pdf (Esta pendiente de actualizar)
  El script para la base de datos esta en el mismo directorio

DESCRIPCIÓN
  FRISV es una tienda online especializada en camisetas de fútbol, tanto actuales como retro. La web ofrece tres formas de conseguir
  camisetas: mediante compra directa, participando en subastas o a través de un sistema de cajas sorpresa, donde el usuario 
  compra sin saber qué camiseta recibirá.
  
  El catálogo está organizado por equipos, países, años y colores de camiseta.
  
  Los usuarios pueden explorar la web sin registrarse, pero deberán iniciar sesión para comprar o  pujar.
  Además existirá un historial de compras y pujas accesible para los usuarios registrados.
  
  Los administradores tendrán acceso a la gestión de subastas y emails de los usuarios. (Catalogo y pedidos como mejoras)

PARTE PÚBLICA

  - Ver el catálogo completo de camisetas.
  - Filtrar camisetas por equipo, país, año o color.
  - Ver detalles de cada camiseta: imagen, descripción, tipo (retro/actual), equipo, etc.
  - Ver cajas sorpresa.
  - Consultar las subastas activas (sin pujar).
  - Usar el buscador para encontrar camisetas concretas.
  - Registrarse e iniciar sesión para acceder a más funcionalidades.
  - Iniciar sesión en administrador (Lo ocultariamos si la pagina la quisieramos publicar)
  Pendiente de implementar - Acceder a la página de contacto o preguntas frecuentes. 
LISTADO EN PÚBLICA
- ENCamiseta
- ENCategoria
- ENSubasta
- ENCajaSorpresa
- ENProveedores (Pendiente)

PARTE PRIVADA (Cuando el usuario esta registrado)
  - Comprar camisetas directamente desde el catálogo.
  - Comprar cajas sorpresa.
  - Participar en subastas realizando pujas.
  - Ver el estado de las subastas en las que participa.
  - Consultar sus pujas
  - Guardar en el carrito los productos de forma independiente para cada usuario
  Pendiente de implementa - Consultar su historial de compras
  - Modificar sus datos personales y dirección de envío.
  Pendiente de implementa - Eliminar su cuenta.

LISTADO EN PRIVADA

- ENUsuarioRegistrado
- ENPedido
- ENPuja
- ENEnvio
- ENCarrito
- ENSubasta (Reutilizado de la parte pública)
- ENCamiseta (Reutilizado de la parte pública)
- ENCajaSorpresa (Reutilizado de la parte pública)
- ENAdmin
Los administrador podrán:
  - Enviar avisos al email de los usuarios
  - Crear y gestionar subastas.
  - Consultar beneficios
  Pediente de implentar - Consultar pedidos


LISTA DE MEJORAS
  -Mapa interactivo
  -Lista de deseos
  -Reseñas de las ventas
  -Chat de soporte al cliente
  -Panel de estadisticas para administradores (implementado beneficios por ventas)
  -Ranking de usuarios en pujas (implementado)
  -Enlaces con redes 
  -Revelación de la caja sorpresa (implementado)

Trabajo realizado por cada miembro:

Francisco Torres (Coordinador):
-Pagina final de carrito, EN y CAD Carrito para guardar el de cada usuario y controlar el stock
-Pagina de Registro, metodos EN CAD UsuarioRegistrado y sistema de encriptacion de contraseñas
-Gráfica de beneficios mensual en Admin (Usando CADPedido)

Francisco Navarro:
-EN y CAD de Cajas Sorpresa, para que, al comprar una caja, el usuario reciba de forma aleatoria una camiseta sorpresa
-Implementación del EN y CAD del Usuario Público, diseñado para gestionar la información de los usuarios no registrados. Aunque esta parte no fue finalmente integrada en el proyecto
-Creación de la página principal de las Cajas Sorpresa, donde se puden comprar las distintas cajas
-Desarrollo de la página de resultado de la Caja Sorpresa, que muestra el contenido obtenido por el usuario tras realizar la compra.

Izan Ruzafa:
-Implementación de las funciones de Puja y Subasta, junto con sus clases EN y CAD.
-Desarrollo de la parte visual de las páginas .aspx de ambas secciones.
-Incorporación de la opción de crear y cancelar subastas desde el panel de administrador.

Vicente Serna:
-EN y CAD: Proveedores y Admin para guardar los datos de proveedores y las credenciales de inicio de sesión de admin.
-Páginas de gestión de administrador: LoginAdmin.aspx y AdminHome.aspx y envío masivo de mails (implementado pero no funcional)
-Página de compra: Compra.aspx completa
-Primera implementación de carrito sin EN CAD, y apartado visual de la pagina

Ramón Pastor:
-EN y CAD de Camiseta y Pedido
-Implementacio inicial pagina maestra
-Pagina por defecto, mostrar camisetas y buscador
-Tramitar pedido en carrito (guardar pedido en la base de datos)

Santiago Redondo:
-En y cad de Categoría y Envío 
-Alguna función de Usuario Registrado 
-Implementación del Inicio de sesión y cerrar sesión 
-Implementación del actualizar perfil 
-Búsqueda mediante Categoría 
-Mejoras en la parte visual de camisetas y menú.

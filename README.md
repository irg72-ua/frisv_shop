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

LISTADO EN PÚBLICA
- ENCamiseta
- ENCategoria
- ENSubasta
- ENCajaSorpresa
- ENProveedores (No se llega a implementar)

PARTE PRIVADA (Cuando el usuario esta registrado)
  - Comprar camisetas directamente desde el catálogo.
  - Comprar cajas sorpresa.
  - Participar en subastas realizando pujas.
  - Ver el estado de las subastas en las que participa.
  - Consultar sus pujas
  - Guardar en el carrito los productos de forma independiente para cada usuario
  - Modificar sus datos personales y dirección de envío.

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
  - Consultar pedidos


LISTA DE MEJORAS
  -Mapa interactivo
  -Lista de deseos
  -Reseñas de las ventas
  -Chat de soporte al cliente
  -Panel de estadisticas para administradores (implementado beneficios por ventas)
  -Ranking de usuarios en pujas (implementado)
  -Enlaces con redes (implementado)
  -Revelación de la caja sorpresa (implementado)

Trabajo realizado por cada miembro:

Francisco Torres (Coordinador):
-Pagina final de carrito + EN y CAD Carrito + Ajax al modificar las cantidades y borrar 
-Pagina de Registro + EN CAD UsuarioRegistrado + sistemas de encriptacion de contraseñas
-Gráfica de beneficios mensual en Admin (Lista de mejoras)

Francisco Navarro:
-EN y CAD de Cajas Sorpresa, creación de la página principal de las Cajas Sorpresa, y pagina de pago obligatorio para la caja 
-Página de resultado de la Caja Sorpresa , que muestra el contenido obtenido por el usuario tras realizar la compra, según la caja comprada 
-Implementación del EN y CAD del Usuario Público, aunque esta parte no fue finalmente integrada en el proyecto 
–Añadida la mejora redes sociales.

Izan Ruzafa:
-Implementación de las funciones de Puja y Subasta, junto con sus clases EN y CAD.
-Desarrollo de la parte visual de las páginas .aspx de ambas secciones.
-Incorporación de la opción de crear y cancelar subastas desde el panel de administrador.

Vicente Serna:
-EN y CAD: Proveedores(no implementado) y Admin para guardar los datos de proveedores y las credenciales de inicio de sesión de admin.
-Páginas de gestión de administrador: LoginAdmin.aspx y AdminHome.aspx y envío masivo de mails
-Página de compra: Compra.aspx completa
-Primera implementación de carrito sin EN CAD, y apartado visual de la pagina

Ramón Pastor:
-EN y CAD de Camiseta y Pedido
-Implementacio inicial pagina maestra
-Pagina por defecto, mostrar camisetas y buscador
-Tramitar pedido en carrito (guardar pedido en la base de datos) y comprobar stock
-Gestionar y ver pedidos en administrador

Santiago Redondo:
Santiago Redondo: 
-EN CAD de Categoría + EN CAD de Usuario Registrado junto con Paco. 
-implementación de Inicio de Sesión y de controladores y validadores. 
-Creación de carpeta Excepciones personalizadas para controlar el inicio de sesión. 
-Uso de JS para mostrar y dejar de mostrar las contraseñas. Diseño del Master  y cambios en la visibilidad de los apartados para parte publica y privada. 
-Retoques de css en el Inicio para las camisetas. 
-Actualizar y ver los datos de tu perfil. 
-Uso de la categoría para poder filtrar las camisetas en el buscador.

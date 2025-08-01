create database PasaYa;
go
use PasaYa;
go
select * from Articulos
---------------------------------------------------------------------------------------------------------------------
create table Usuarios (
    UsuarioID int identity(1,1) primary key,
    Nombre nvarchar(100) not null,
    ApellidoPaterno nvarchar(100) not null,
    ApellidoMaterno nvarchar(100) not null,
    CedulaIdentidad nvarchar(20) not null,
    FechaNacimiento DATETIME not null,
    Telefono nvarchar(8),
    Correo nvarchar(100) not null unique,
    PasswordHash nvarchar(255) not null,
    TipoUsuario nvarchar(20) not null check (TipoUsuario in ('Cliente', 'Administrador')),
    Saldo decimal(10, 2) default 0.00,
    FechaRegistro datetime default getdate()
);
go
select * from Articulos
insert into Usuarios (
    Nombre, ApellidoPaterno, ApellidoMaterno,
    CedulaIdentidad, FechaNacimiento, Telefono,
    Correo, PasswordHash, TipoUsuario, Saldo, FechaRegistro
) values (
    'Josue', 'Claros', 'Roca',
    '123456789', '2005-01-19', '1234567',
    'josueclaros@gmail.com', '123456', 'Administrador', 50.00,getdate()
);
go
create procedure sp_login_admin
    @Correo nvarchar(100),
    @PasswordHash nvarchar(255)
as
begin
    select UsuarioID, Nombre, ApellidoPaterno, ApellidoMaterno, Correo
    from Usuarios
    where Correo = @Correo and PasswordHash = @PasswordHash and TipoUsuario = 'Administrador'
end
go
create procedure sp_login_usuario
    @Correo nvarchar(100),
    @PasswordHash nvarchar(255)
as
begin
    select UsuarioID, Nombre, ApellidoPaterno, ApellidoMaterno, Correo, TipoUsuario
    from Usuarios
    where Correo = @Correo AND PasswordHash = @PasswordHash
end
go
------------------------------------------------------------------------------------------------
-----------------------------------------------------------------------------------------------
create table Presentacion (
    PresentacionID int identity(1,1) primary key,
    NombrePresentacion varchar(30) not null,
    DescripcionPresentacion varchar(200) not null,
    Estado bit default 1
);
go
create procedure sp_insertar_presentacion  
    @NombrePresentacion nvarchar(50),  
    @DescripcionPresentacion nvarchar(256),
    @PresentacionID int output
as
begin
    insert into Presentacion (NombrePresentacion, DescripcionPresentacion)  
    values (@NombrePresentacion, @DescripcionPresentacion)
    
    set @PresentacionID = scope_identity()
end
go
create procedure sp_eliminar_presentacion
    @PresentacionID int
as
begin
    delete from Presentacion where PresentacionID = @PresentacionID
end
go
create procedure sp_mostrar_presentacion
as
begin
    select * from Presentacion
end
go
create procedure sp_buscar_presentacion
    @TextoBuscar nvarchar(50)
as
begin
    select * from Presentacion
    where NombrePresentacion like '%' + @TextoBuscar + '%'
end
go
create procedure sp_editar_presentacion
    @PresentacionID int,
    @NombrePresentacion nvarchar(50),
    @DescripcionPresentacion nvarchar(256)
as
begin
    update Presentacion
    set NombrePresentacion = @NombrePresentacion,
        DescripcionPresentacion = @DescripcionPresentacion
    where PresentacionID = @PresentacionID
end
go
---------------------------------------------------------------------------------------------------------------
---------------------------------------------------------------------------------------------------------------
create table Categoria (
    CategoriaID int identity(1,1) primary key,
    NombreCategoria nvarchar(100) not null,
    DescripcionCategoria nvarchar(200) null,
	Estado bit default 1
);
create procedure sp_insertar_categoria
    @NombreCategoria nvarchar(100),
    @DescripcionCategoria nvarchar(200)
as
begin
    insert into Categoria (NombreCategoria, DescripcionCategoria)
    values (@NombreCategoria, @DescripcionCategoria);
end
go
create procedure sp_editar_categoria
    @CategoriaID int,
    @NombreCategoria nvarchar(100),
    @DescripcionCategoria nvarchar(200)
as
begin
    update Categoria
    set NombreCategoria = @NombreCategoria,
        DescripcionCategoria = @DescripcionCategoria
    where CategoriaID = @CategoriaID;
end
go
create procedure sp_eliminar_categoria
    @CategoriaID int
as
begin
    delete from Categoria where CategoriaID = @CategoriaID;
end
go
create PROCEDURE sp_mostrar_categoria
as
begin
    select CategoriaID, NombreCategoria, DescripcionCategoria
    from Categoria
    where Estado = 1
end
go
create procedure sp_buscar_categoria
    @nombre nvarchar(50)
as
begin
    select * from Categoria
    where NombreCategoria LIKE '%' + @nombre + '%'
end
select * from Categoria
----------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------
create table Articulos (
    ArticuloID int identity(1,1) primary key,
    Codigo nvarchar(50) not null unique,
    Nombre nvarchar(100) not null,
    Precio decimal(18,2) not null,
    Stock int not null,
    CategoriaID int not null,
    PresentacionID int not null,
    Descripcion nvarchar(256) null,
    Imagen varbinary(max) null,
    Estado bit not null default 1,
    constraint FK_Articulos_Categoria foreign key (CategoriaID) references Categoria(CategoriaID),
    constraint FK_Articulos_Presentacion foreign key (PresentacionID) references Presentacion(PresentacionID)
);
go
create procedure sp_insertar_articulo
    @Codigo varchar(50),
    @Nombre varchar(100),
    @Descripcion nvarchar(256),
    @CategoriaID int,
    @PresentacionID int,
    @Imagen varbinary(max),
    @Precio decimal(18,2),
    @Stock int
as
begin
    insert into Articulos(Codigo, Nombre, Descripcion, CategoriaID, PresentacionID, Imagen, Precio, Stock)
    values (@Codigo, @Nombre, @Descripcion, @CategoriaID, @PresentacionID, @Imagen, @Precio, @Stock)
end
go
create procedure sp_editar_articulo
    @ArticuloID int,
    @Codigo nvarchar(50),
    @Nombre nvarchar(100),
    @Precio decimal(18,2),
    @Stock int,
    @CategoriaID int,
    @PresentacionID int,
    @Descripcion nvarchar(256),
    @Imagen varbinary(max)
as
begin
    update Articulos
    set Codigo = @Codigo,
        Nombre = @Nombre,
        Precio = @Precio,
        Stock = @Stock,
        CategoriaID = @CategoriaID,
        PresentacionID = @PresentacionID,
        Descripcion = @Descripcion,
        Imagen = @Imagen
    where ArticuloID = @ArticuloID
end
go
create procedure sp_eliminar_articulo
    @ArticuloID int
as
begin
    delete from Articulos where ArticuloID = @ArticuloID
end
go
create procedure sp_mostrar_articulo
as
begin
    select a.ArticuloID, a.Codigo, a.Nombre, a.Precio, a.Stock,
           a.CategoriaID,
           a.PresentacionID,
           c.NombreCategoria, p.NombrePresentacion, a.Descripcion, a.Imagen, a.Estado
    from Articulos a
    inner join Categoria c on a.CategoriaID = c.CategoriaID
    inner join Presentacion p on a.PresentacionID = p.PresentacionID
end
go
create procedure sp_buscar_articulo
    @TextoBuscar nvarchar(100)
as
begin
    select * from Articulos
    where Nombre like '%' + @TextoBuscar + '%'
end
go
-------------------------------------------------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------------------------------------
CREATE TABLE Carritos (
    CarritoID int identity(1,1) primary key,
    UsuarioID int not null,
    FechaCreacion datetime not null,
    Estado nvarchar(50) not null default 'Pendiente',
    Confirmado bit default 0,
    foreign key (UsuarioID) references Usuarios(UsuarioID)
);
go
create table CarritoDetalles (
    CarritoDetalleID int identity(1,1) primary key,
    CarritoID int not null,
    ArticuloID int not null,
    Cantidad int not null,
    PrecioUnitario decimal(10,2),
    foreign key (CarritoID) references Carritos(CarritoID),
    foreign key (ArticuloID) references Articulos(ArticuloID)
);
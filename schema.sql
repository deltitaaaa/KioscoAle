-- Kiosco Ale - esquema para MariaDB / MySQL Community
-- Se aplica con: mysql -u root -p < schema.sql

CREATE DATABASE IF NOT EXISTS KioscoAleDB
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE KioscoAleDB;

CREATE TABLE IF NOT EXISTS productos (
  id            BIGINT AUTO_INCREMENT PRIMARY KEY,
  nombre        VARCHAR(150) NOT NULL,
  codigo_barras VARCHAR(64)  NULL,
  categoria     VARCHAR(80)  NOT NULL DEFAULT 'Sin categoría',
  unidad        VARCHAR(40)  NOT NULL DEFAULT 'Unidad',
  medida        DECIMAL(12,3) NOT NULL DEFAULT 0,
  precio        DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad      INT          NOT NULL DEFAULT 0,
  foto          LONGBLOB     NULL,
  fecha_ingreso DATETIME     NOT NULL,
  UNIQUE KEY uk_productos_codigo (codigo_barras),
  KEY idx_productos_nombre (nombre)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS empleados (
  id          BIGINT AUTO_INCREMENT PRIMARY KEY,
  nombre      VARCHAR(120) NOT NULL,
  dni         VARCHAR(30)  NOT NULL,
  activo      TINYINT(1)   NOT NULL DEFAULT 1,
  fecha_alta  DATETIME     NOT NULL,
  UNIQUE KEY uk_empleados_dni (dni)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ventas (
  id                 BIGINT AUTO_INCREMENT PRIMARY KEY,
  numero             INT NOT NULL,
  fecha              DATETIME NOT NULL,
  total              DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad_articulos INT NOT NULL DEFAULT 0,
  unidades           DECIMAL(12,3) NOT NULL DEFAULT 0,
  empleado_id        BIGINT NULL,
  empleado_nombre    VARCHAR(120) NOT NULL DEFAULT 'Administrador',
  comision           DECIMAL(12,2) NOT NULL DEFAULT 0,
  UNIQUE KEY uk_ventas_numero (numero),
  KEY idx_ventas_fecha (fecha),
  KEY idx_ventas_empleado (empleado_id),
  CONSTRAINT fk_ventas_empleado FOREIGN KEY (empleado_id)
    REFERENCES empleados(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS venta_items (
  id              BIGINT AUTO_INCREMENT PRIMARY KEY,
  venta_id        BIGINT NOT NULL,
  codigo_barras   VARCHAR(64)  NULL,
  id_producto     BIGINT NULL,
  nombre          VARCHAR(150) NOT NULL,
  categoria       VARCHAR(80)  NOT NULL DEFAULT '',
  unidad          VARCHAR(40)  NOT NULL DEFAULT 'Unidad',
  medida          DECIMAL(12,3) NOT NULL DEFAULT 0,
  precio_unitario DECIMAL(12,2) NOT NULL DEFAULT 0,
  cantidad        DECIMAL(12,3) NOT NULL DEFAULT 1,
  KEY idx_items_venta (venta_id),
  KEY idx_items_codigo (codigo_barras),
  CONSTRAINT fk_items_venta FOREIGN KEY (venta_id)
    REFERENCES ventas(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

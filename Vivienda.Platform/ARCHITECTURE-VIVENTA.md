# Arquitectura Viventa

Este documento aterriza lo discutido en la reunion al estado actual del proyecto.

## Vision acordada

La plataforma se construira sobre `Oqtane + Blazor + .NET` como base comun para varios frentes:

- sitio web comercial B2C
- sitios transaccionales
- ViveHome
- migrantes
- constructoras
- consultores
- futuros accesos para bancos

La idea no es crear una sola app monolitica de negocio, sino una plataforma portal multi-tenant y modular que permita sacar productos rapido sobre una misma base tecnica.

## Modelo objetivo

### 1. Plataforma base

`Oqtane` se usara como framework de portal para resolver:

- autenticacion
- tenants
- sitios
- paginas
- rutas
- themes
- modulos
- seguridad
- jobs
- providers de almacenamiento

### 2. Composicion de UI

La UI se compone por:

- `Theme`: layout general de una experiencia
- `Page`: ruta o pantalla
- `Pane`: zona del layout
- `Module`: funcionalidad concreta montada dentro del pane

Esto implica que experiencias como `login`, `home`, `admin` o `transaccional` no deberian resolverse solo con CSS sobre una pagina generica, sino con una combinacion correcta de `theme + page + module`.

### 3. Modelo multi-tenant

La direccion objetivo es multi-tenant. Cada tenant representa una sombrilla funcional o comercial distinta.

Ejemplos discutidos:

- tenant comercial B2C
- tenant migrantes
- tenant constructoras
- tenant ViveHome

Cada tenant puede tener uno o varios sitios y branding propio.

### 4. Separacion de datos

Se acordo separar claramente dos tipos de base de datos:

- `DB Oqtane`: portal, usuarios, seguridad, paginas, modulos, aliases, configuracion
- `DB Dominio`: datos de negocio de cada producto o tenant

Ejemplos de dominio:

- proyectos
- unidades
- cotizaciones
- oportunidades
- integraciones de negocio

La base Oqtane no deberia terminar absorbiendo los datos de negocio.

### 5. Infraestructura esperada

La idea planteada en la reunion apunta a algo de este estilo:

- `CloudFront`
- `Application Load Balancer`
- resolucion de tenant por `host header`
- `AWS Fargate` para el contenedor Oqtane
- `Amazon RDS PostgreSQL`
- `Amazon S3` para contenido/assets por tenant con aislamiento por prefijo o estrategia equivalente

## Lo implementado hoy

Hoy la solucion ya tiene una base funcional real:

- proyecto generado desde el template de `Oqtane`
- `Blazor` funcionando
- `PostgreSQL` configurado
- instalacion de Oqtane operativa
- autenticacion base operativa
- modulo custom `Viventa Login`
- primer `theme` custom para login: `Viventa Login Theme`

## Lo que ya cumple frente a la reunion

- Se valido que `Oqtane` si sirve como framework base.
- Ya estamos trabajando sobre `Blazor`.
- Ya existe extension por `modulos`.
- Ya existe la nocion de `theme` personalizada.
- Ya dejamos una primera experiencia de login propia en lugar del login generico.
- Ya tenemos una base tecnica compatible con el enfoque `theme + page + module`.

## Lo que todavia NO esta resuelto

### 1. Multi-tenant real

Todavia no hay tenants de negocio configurados ni una estrategia formal de provisionamiento.

Falta porque:

- apenas se levanto el tenant base local
- no se han definido dominios finales, aliases ni separacion por entorno

### 2. Base de datos de dominio

Hoy solo existe la base de datos de `Oqtane`.

Falta porque:

- aun no se ha modelado el primer bounded context de negocio
- no se ha definido contrato de acceso entre portal y dominio

### 3. Theme strategy completa

Ya existe un `theme` de login, pero no existe todavia una familia completa de themes.

Falta:

- theme publico/comercial
- theme administrativo
- page themes especializados cuando aplique

### 4. Login productizado

El login ya existe como modulo, pero aun requiere cierre funcional:

- dejar una sola instancia del modulo en `/login`
- asignar el `Viventa Login Theme` a la pagina `login`
- revisar titulo del modulo y configuracion final de la pagina

### 5. Storage provider por tenant

No se ha implementado aun provider de almacenamiento orientado a tenant.

### 6. Modulos de negocio

Todavia no existen modulos del dominio real de Viventa.

Faltan por ejemplo:

- proyectos
- cotizaciones
- pipeline comercial
- administracion de unidades
- integraciones

## Recomendacion de siguientes pasos

### Fase 1. Base visual y de experiencia

- dejar el login con su theme propio
- definir theme publico
- definir theme administrativo

### Fase 2. Base funcional

- definir tenant inicial real
- definir primer modulo de negocio
- separar claramente DB portal vs DB dominio

### Fase 3. Base operativa

- definir estrategia de storage por tenant
- definir estrategia de despliegue
- formalizar resolucion de tenant por dominio

## Criterio para decidir bien

Si algo pertenece a experiencia portal, contenido, composicion de pagina o seguridad del sitio, normalmente debe vivir en `Oqtane`.

Si algo pertenece al negocio de Viventa, normalmente debe vivir en una `DB de dominio` y entrar a Oqtane a traves de servicios o modulos propios.

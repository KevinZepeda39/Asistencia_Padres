-- Script para actualizar los hashes de contraseñas a minúsculas
-- Este script corrige el problema de mayúsculas/minúsculas en los hashes

-- Actualizar hash del usuario 'admin' con contraseña 'admin123'
UPDATE usuarios 
SET ContraseñaHash = '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9'
WHERE NombreUsuario = 'admin';

-- Actualizar hash del usuario 'usuario1' con contraseña 'password123'  
UPDATE usuarios 
SET ContraseñaHash = 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f'
WHERE NombreUsuario = 'usuario1';

-- Verificar los cambios
SELECT 
    IdUsuario,
    NombreUsuario,
    ContraseñaHash,
    Rol,
    Estado
FROM usuarios 
WHERE NombreUsuario IN ('admin', 'usuario1');

-- Credenciales para probar:
-- admin / admin123
-- usuario1 / password123

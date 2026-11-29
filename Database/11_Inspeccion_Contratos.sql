-- Solo metadatos. Ejecutar en BurgerBite_Dev con VIEW DEFINITION y custodiar la salida.
IF DB_NAME() <> N'BurgerBite_Dev'
    THROW 50001, N'Base de datos incorrecta.', 1;

-- Procedimientos, vistas, parámetros y tipos de tabla.
SELECT SCHEMA_NAME(o.schema_id) AS Esquema, o.name, o.type_desc, m.definition
FROM sys.objects AS o LEFT JOIN sys.sql_modules AS m ON m.object_id = o.object_id
WHERE o.is_ms_shipped = 0 AND o.type IN ('P', 'V', 'TR', 'FN', 'IF', 'TF')
ORDER BY Esquema, o.type, o.name;

SELECT SCHEMA_NAME(o.schema_id) AS Esquema, o.name AS Objeto, p.parameter_id, p.name,
    TYPE_NAME(p.user_type_id) AS Tipo, p.max_length, p.precision, p.scale, p.is_output, p.is_readonly
FROM sys.parameters AS p JOIN sys.objects AS o ON o.object_id = p.object_id
WHERE o.is_ms_shipped = 0 ORDER BY Esquema, Objeto, p.parameter_id;

-- Columnas, valores predeterminados, identidades y expresiones calculadas.
SELECT SCHEMA_NAME(o.schema_id) AS Esquema, o.name AS Objeto, o.type_desc,
    c.column_id, c.name AS Columna, TYPE_NAME(c.user_type_id) AS Tipo,
    c.max_length, c.precision, c.scale, c.collation_name, c.is_nullable,
    ic.seed_value, ic.increment_value, dc.name AS RestriccionDefault, dc.definition AS ValorDefault,
    cc.definition AS Expresion, cc.is_persisted
FROM sys.objects AS o JOIN sys.columns AS c ON c.object_id = o.object_id
LEFT JOIN sys.identity_columns AS ic ON ic.object_id = c.object_id AND ic.column_id = c.column_id
LEFT JOIN sys.default_constraints AS dc ON dc.object_id = c.default_object_id
LEFT JOIN sys.computed_columns AS cc ON cc.object_id = c.object_id AND cc.column_id = c.column_id
WHERE o.is_ms_shipped = 0 AND o.type IN ('U', 'TT')
ORDER BY Esquema, Objeto, c.column_id;

SELECT SCHEMA_NAME(schema_id) AS Esquema, name, OBJECT_NAME(type_table_object_id) AS ObjetoColumnas
FROM sys.table_types ORDER BY Esquema, name;

-- Claves e índices, incluidos los del tipo de tabla y los filtros de índices.
SELECT OBJECT_SCHEMA_NAME(i.object_id) AS Esquema, OBJECT_NAME(i.object_id) AS Objeto,
    i.name, i.type_desc, i.is_unique, i.is_primary_key, i.is_unique_constraint, i.is_disabled,
    i.filter_definition, c.name AS Columna, ic.key_ordinal, ic.is_descending_key, ic.is_included_column
FROM sys.indexes AS i JOIN sys.objects AS o ON o.object_id = i.object_id
JOIN sys.index_columns AS ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE o.is_ms_shipped = 0
ORDER BY Esquema, Objeto, i.name, ic.index_column_id;

SELECT fk.name, OBJECT_SCHEMA_NAME(fk.parent_object_id) AS Esquema, OBJECT_NAME(fk.parent_object_id) AS Tabla,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS Columna,
    OBJECT_SCHEMA_NAME(fk.referenced_object_id) AS EsquemaDestino,
    OBJECT_NAME(fk.referenced_object_id) AS TablaDestino,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ColumnaDestino,
    fk.delete_referential_action_desc, fk.update_referential_action_desc, fk.is_disabled, fk.is_not_trusted
FROM sys.foreign_keys AS fk JOIN sys.foreign_key_columns AS fkc ON fkc.constraint_object_id = fk.object_id
ORDER BY Esquema, Tabla, fk.name, fkc.constraint_column_id;

SELECT OBJECT_SCHEMA_NAME(parent_object_id) AS Esquema, OBJECT_NAME(parent_object_id) AS Tabla,
    name, definition, is_disabled, is_not_trusted
FROM sys.check_constraints ORDER BY Esquema, Tabla, name;

-- Roles, membresías y permisos explícitos. No extrae credenciales ni datos de negocio.
SELECT name, is_fixed_role FROM sys.database_principals WHERE type = 'R' ORDER BY name;
SELECT r.name AS Rol, m.name AS Miembro
FROM sys.database_role_members AS rm
JOIN sys.database_principals AS r ON r.principal_id = rm.role_principal_id
JOIN sys.database_principals AS m ON m.principal_id = rm.member_principal_id
ORDER BY Rol, Miembro;

SELECT USER_NAME(grantee_principal_id) AS Beneficiario, USER_NAME(grantor_principal_id) AS Otorgante,
    class_desc, major_id, minor_id, state_desc, permission_name,
    CASE class WHEN 1 THEN QUOTENAME(OBJECT_SCHEMA_NAME(major_id)) + N'.' + QUOTENAME(OBJECT_NAME(major_id))
        WHEN 3 THEN SCHEMA_NAME(major_id) WHEN 6 THEN TYPE_NAME(major_id) END AS Objeto,
    CASE WHEN class = 1 AND minor_id > 0 THEN COL_NAME(major_id, minor_id) END AS Columna
FROM sys.database_permissions ORDER BY Beneficiario, class_desc, Objeto, minor_id, permission_name;

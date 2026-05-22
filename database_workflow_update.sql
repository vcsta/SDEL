-- ============================================================
--  CSF Enrollment System - Workflow Update Migration
--  Run this once on an existing csf_enrollment database.
-- ============================================================

USE csf_enrollment;
GO

-- Allow Registrar/Cashier accounts on databases created from older scripts.
DECLARE @roleConstraint sysname;
SELECT TOP 1 @roleConstraint = cc.name
FROM sys.check_constraints cc
JOIN sys.columns c
  ON c.object_id = cc.parent_object_id
 AND c.column_id = cc.parent_column_id
WHERE cc.parent_object_id = OBJECT_ID('users')
  AND c.name = 'role';

IF @roleConstraint IS NOT NULL
BEGIN
    DECLARE @dropRoleSql NVARCHAR(MAX);
    SET @dropRoleSql = N'ALTER TABLE users DROP CONSTRAINT ' + QUOTENAME(@roleConstraint);
    EXEC sp_executesql @dropRoleSql;
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('users')
      AND name = 'CK_users_role_portal'
)
BEGIN
    ALTER TABLE users
    ADD CONSTRAINT CK_users_role_portal
    CHECK (role IN ('Student','Staff','Admin','Registrar','Cashier'));
END
GO

-- Add student status/section fields used by the revised workflow.
IF COL_LENGTH('students', 'class_section') IS NULL
BEGIN
    ALTER TABLE students ADD class_section NVARCHAR(50) NULL;
END
GO

IF COL_LENGTH('students', 'enrollment_status') IS NULL
BEGIN
    ALTER TABLE students
    ADD enrollment_status NVARCHAR(30) NOT NULL
        CONSTRAINT DF_students_enrollment_status DEFAULT 'Not Enrolled';
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('students')
      AND name = 'CK_students_enrollment_status'
)
BEGIN
    ALTER TABLE students
    ADD CONSTRAINT CK_students_enrollment_status
    CHECK (enrollment_status IN ('Enrolled','Not Enrolled','Dropped'));
END
GO

-- Make sure enrollments can track the current physical workflow stages.
IF COL_LENGTH('enrollments', 'updated_at') IS NULL
BEGIN
    ALTER TABLE enrollments
    ADD updated_at DATETIME NOT NULL
        CONSTRAINT DF_enrollments_updated_at DEFAULT GETDATE();
END
GO

DECLARE @statusConstraint sysname;
SELECT TOP 1 @statusConstraint = cc.name
FROM sys.check_constraints cc
JOIN sys.columns c
  ON c.object_id = cc.parent_object_id
 AND c.column_id = cc.parent_column_id
WHERE cc.parent_object_id = OBJECT_ID('enrollments')
  AND c.name = 'status';

IF @statusConstraint IS NOT NULL
BEGIN
    DECLARE @dropStatusSql NVARCHAR(MAX);
    SET @dropStatusSql = N'ALTER TABLE enrollments DROP CONSTRAINT ' + QUOTENAME(@statusConstraint);
    EXEC sp_executesql @dropStatusSql;
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('enrollments')
      AND name = 'CK_enrollments_status_portal'
)
BEGIN
    ALTER TABLE enrollments
    ADD CONSTRAINT CK_enrollments_status_portal
    CHECK (status IN ('Pending','For Testing','For Requirements','For Payment','Enrolled','Rejected'));
END
GO

-- Replace old plain-text seed passwords with SHA-256 hashes used by the app.
IF EXISTS (SELECT 1 FROM users WHERE username = 'admin')
BEGIN
    UPDATE users
    SET password = '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2',
        role = 'Admin',
        is_active = 1
    WHERE username = 'admin';
END
ELSE
BEGIN
    INSERT INTO users (username, password, full_name, role)
    VALUES ('admin', '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2', 'System Administrator', 'Admin');
END
GO

IF EXISTS (SELECT 1 FROM users WHERE username = 'registrar')
BEGIN
    UPDATE users
    SET password = '7f2689caeaf33345f39230bd10eadc1b845afbc40314ed9fc75b6d9c6b1c532c',
        role = 'Registrar',
        is_active = 1
    WHERE username = 'registrar';
END
ELSE
BEGIN
    INSERT INTO users (username, password, full_name, role)
    VALUES ('registrar', '7f2689caeaf33345f39230bd10eadc1b845afbc40314ed9fc75b6d9c6b1c532c', 'Head Registrar', 'Registrar');
END
GO

IF EXISTS (SELECT 1 FROM users WHERE username = 'cashier1')
BEGIN
    UPDATE users
    SET password = '17f6ac95a64ce52e0a827f824a7b73c324b2c9a1801e59089fa77f1b3463c0f2',
        role = 'Cashier',
        is_active = 1
    WHERE username = 'cashier1';
END
ELSE
BEGIN
    INSERT INTO users (username, password, full_name, role)
    VALUES ('cashier1', '17f6ac95a64ce52e0a827f824a7b73c324b2c9a1801e59089fa77f1b3463c0f2', 'Cashier On Duty', 'Cashier');
END
GO

-- Sync existing enrolled records into the student summary columns.
UPDATE s
SET enrollment_status = 'Enrolled',
    class_section = COALESCE(NULLIF(e.section, ''), s.class_section)
FROM students s
JOIN enrollments e ON e.student_id = s.student_id
WHERE e.status = 'Enrolled';
GO

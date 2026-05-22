-- ============================================================
--  Colegio de San Francisco — Enrollment System
--  Database Setup Script (SQL Server / SSMS)
--  Run this in SQL Server Management Studio
-- ============================================================

-- Step 1: Create the database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'csf_enrollment')
    CREATE DATABASE csf_enrollment;
GO

USE csf_enrollment;
GO





-- ──────────────────────────────────────────────
--  USERS
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='users' AND xtype='U')
CREATE TABLE users (
    user_id     INT IDENTITY(1,1) PRIMARY KEY,
    username    NVARCHAR(50)  NOT NULL UNIQUE,
    password    NVARCHAR(255) NOT NULL,
    full_name   NVARCHAR(120) NOT NULL,
    role        NVARCHAR(20)  NOT NULL DEFAULT 'Student'
                    CHECK (role IN ('Student','Staff','Admin','Registrar','Cashier')),
    is_active   BIT           NOT NULL DEFAULT 1,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ──────────────────────────────────────────────
--  STUDENTS
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='students' AND xtype='U')
CREATE TABLE students (
    student_id      INT IDENTITY(1,1) PRIMARY KEY,
    user_id         INT           NULL,
    lrn             NVARCHAR(20)  NULL UNIQUE,
    last_name       NVARCHAR(60)  NOT NULL,
    first_name      NVARCHAR(60)  NOT NULL,
    middle_name     NVARCHAR(60)  NULL,
    date_of_birth   DATE          NOT NULL,
    gender          NVARCHAR(10)  NOT NULL CHECK (gender IN ('Male','Female','Other')),
    home_address    NVARCHAR(255) NOT NULL,
    guardian_name   NVARCHAR(120) NOT NULL,
    contact_number  NVARCHAR(20)  NOT NULL,
    email_address   NVARCHAR(120) NULL,
    student_type    NVARCHAR(20)  NOT NULL DEFAULT 'New Student'
                        CHECK (student_type IN ('New Student','Old Student','Transferee')),
    previous_school NVARCHAR(150) NULL,
    last_year_level NVARCHAR(50)  NULL,
    photo_path      NVARCHAR(255) NULL,
    class_section   NVARCHAR(50)  NULL,
    enrollment_status NVARCHAR(30) NOT NULL DEFAULT 'Not Enrolled'
                        CHECK (enrollment_status IN ('Enrolled','Not Enrolled','Dropped')),
    created_at      DATETIME      NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (user_id) REFERENCES users(user_id)
);
GO

-- ──────────────────────────────────────────────
--  SCHOOL YEARS
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='school_years' AND xtype='U')
CREATE TABLE school_years (
    sy_id       INT IDENTITY(1,1) PRIMARY KEY,
    sy_label    NVARCHAR(20) NOT NULL,
    is_current  BIT          NOT NULL DEFAULT 0
);
GO

IF NOT EXISTS (SELECT 1 FROM school_years WHERE sy_label = '2025-2026')
    INSERT INTO school_years (sy_label, is_current) VALUES ('2025-2026', 1);
GO

-- ──────────────────────────────────────────────
--  ENROLLMENTS
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='enrollments' AND xtype='U')
CREATE TABLE enrollments (
    enrollment_id   INT IDENTITY(1,1) PRIMARY KEY,
    student_id      INT          NOT NULL,
    sy_id           INT          NOT NULL,
    grade_level     NVARCHAR(30) NOT NULL,
    strand          NVARCHAR(30) NULL,
    section         NVARCHAR(50) NULL,
    enrollment_type NVARCHAR(20) NOT NULL
                        CHECK (enrollment_type IN ('New Student','Old Student','Transferee')),
    current_step    TINYINT      NOT NULL DEFAULT 1,
    status          NVARCHAR(30) NOT NULL DEFAULT 'Pending'
                        CHECK (status IN ('Pending','For Testing','For Requirements','For Payment','Enrolled','Rejected')),
    submitted_at    DATETIME     NOT NULL DEFAULT GETDATE(),
    updated_at      DATETIME     NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (student_id) REFERENCES students(student_id),
    FOREIGN KEY (sy_id)      REFERENCES school_years(sy_id)
);
GO

-- ──────────────────────────────────────────────
--  TESTING
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='testing_schedules' AND xtype='U')
CREATE TABLE testing_schedules (
    schedule_id INT IDENTITY(1,1) PRIMARY KEY,
    test_date   DATE         NOT NULL,
    time_start  TIME         NOT NULL,
    time_end    TIME         NOT NULL,
    venue       NVARCHAR(100) NOT NULL,
    total_slots INT          NOT NULL DEFAULT 30,
    slots_taken INT          NOT NULL DEFAULT 0
);
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='testing_results' AND xtype='U')
CREATE TABLE testing_results (
    result_id       INT IDENTITY(1,1) PRIMARY KEY,
    enrollment_id   INT           NOT NULL,
    schedule_id     INT           NULL,
    reading_score   DECIMAL(5,2)  NULL,
    math_score      DECIMAL(5,2)  NULL,
    science_score   DECIMAL(5,2)  NULL,
    total_score     DECIMAL(5,2)  NULL,
    result_status   NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                        CHECK (result_status IN ('Pending','Passed','Failed','For Interview')),
    examiner_notes  NVARCHAR(MAX) NULL,
    tested_at       DATETIME      NULL,
    FOREIGN KEY (enrollment_id) REFERENCES enrollments(enrollment_id),
    FOREIGN KEY (schedule_id)   REFERENCES testing_schedules(schedule_id)
);
GO

-- ──────────────────────────────────────────────
--  REQUIREMENTS
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='requirement_types' AND xtype='U')
CREATE TABLE requirement_types (
    req_type_id     INT IDENTITY(1,1) PRIMARY KEY,
    req_code        CHAR(2)       NOT NULL UNIQUE,
    req_name        NVARCHAR(120) NOT NULL,
    req_description NVARCHAR(255) NULL,
    is_required     BIT           NOT NULL DEFAULT 1,
    applies_to      NVARCHAR(20)  NOT NULL DEFAULT 'All'
                        CHECK (applies_to IN ('All','New','Old','Transferee','Grade6','Grade10','SHS'))
);
GO

IF NOT EXISTS (SELECT 1 FROM requirement_types WHERE req_code = 'A')
BEGIN
    INSERT INTO requirement_types (req_code, req_name, req_description, is_required, applies_to) VALUES
    ('A', 'Report Card or SF9',        'Original copy required',             1, 'All'),
    ('B', 'PSA / Birth Certificate',   'Original copy',                      1, 'All'),
    ('C', 'Certificate of Good Moral', 'Character',                          1, 'All'),
    ('D', 'Certificate of Completion', 'For Grade 10 completers only',       0, 'Grade10'),
    ('E', 'Photocopy of Diploma',      'For Grade 6 only',                   0, 'Grade6'),
    ('F', 'Certification of Honors',   'If applicable',                      0, 'All'),
    ('G', 'ESC Certificate',           'Computer Generated, if ESC Grantee', 0, 'All'),
    ('H', 'SHS Voucher Certificate',   'If applicable',                      0, 'SHS'),
    ('I', 'Long Brown Envelope',       '1 piece',                            1, 'All'),
    ('J', '2x2 ID Photos (x2)',        'White background',                   1, 'All');
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='enrollment_requirements' AND xtype='U')
CREATE TABLE enrollment_requirements (
    enr_req_id    INT IDENTITY(1,1) PRIMARY KEY,
    enrollment_id INT  NOT NULL,
    req_type_id   INT  NOT NULL,
    is_submitted  BIT  NOT NULL DEFAULT 0,
    date_submitted DATE NULL,
    received_by   NVARCHAR(100) NULL,
    FOREIGN KEY (enrollment_id) REFERENCES enrollments(enrollment_id),
    FOREIGN KEY (req_type_id)   REFERENCES requirement_types(req_type_id)
);
GO

-- ──────────────────────────────────────────────
--  FEES & PAYMENT
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='fee_types' AND xtype='U')
CREATE TABLE fee_types (
    fee_type_id    INT IDENTITY(1,1) PRIMARY KEY,
    fee_name       NVARCHAR(100)  NOT NULL,
    default_amount DECIMAL(10,2)  NOT NULL,
    is_active      BIT            NOT NULL DEFAULT 1
);
GO

IF NOT EXISTS (SELECT 1 FROM fee_types WHERE fee_name = 'Tuition Fee')
BEGIN
    INSERT INTO fee_types (fee_name, default_amount) VALUES
    ('Tuition Fee',        5200.00),
    ('Miscellaneous Fee',   850.00),
    ('Laboratory Fee',      500.00),
    ('PTA Contribution',    300.00),
    ('ID Fee',              150.00),
    ('Books & Modules',    1200.00);
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='payments' AND xtype='U')
CREATE TABLE payments (
    payment_id      INT IDENTITY(1,1) PRIMARY KEY,
    enrollment_id   INT           NOT NULL,
    or_number       NVARCHAR(30)  NULL UNIQUE,
    payment_method  NVARCHAR(10)  NOT NULL DEFAULT 'Cash'
                        CHECK (payment_method IN ('Cash','GCash','Card')),
    amount_tendered DECIMAL(10,2) NULL,
    total_due       DECIMAL(10,2) NOT NULL DEFAULT 0,
    esc_deduction   DECIMAL(10,2) NOT NULL DEFAULT 0,
    payment_date    DATE          NULL,
    cashier_name    NVARCHAR(100) NULL,
    payment_status  NVARCHAR(10)  NOT NULL DEFAULT 'Unpaid'
                        CHECK (payment_status IN ('Unpaid','Partial','Paid','Waived')),
    FOREIGN KEY (enrollment_id) REFERENCES enrollments(enrollment_id)
);
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='payment_items' AND xtype='U')
CREATE TABLE payment_items (
    item_id      INT IDENTITY(1,1) PRIMARY KEY,
    payment_id   INT           NOT NULL,
    fee_type_id  INT           NOT NULL,
    amount       DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (payment_id)  REFERENCES payments(payment_id),
    FOREIGN KEY (fee_type_id) REFERENCES fee_types(fee_type_id)
);
GO

-- ──────────────────────────────────────────────
--  UNIFORM & ID
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='id_photo_schedules' AND xtype='U')
CREATE TABLE id_photo_schedules (
    id_sched_id INT IDENTITY(1,1) PRIMARY KEY,
    sched_date  DATE          NOT NULL,
    time_start  TIME          NOT NULL,
    time_end    TIME          NOT NULL,
    description NVARCHAR(100) NULL,
    total_slots INT           NOT NULL DEFAULT 30,
    slots_taken INT           NOT NULL DEFAULT 0
);
GO

IF NOT EXISTS (SELECT 1 FROM id_photo_schedules WHERE sched_date = '2025-06-23')
BEGIN
    INSERT INTO id_photo_schedules (sched_date, time_start, time_end, description, total_slots, slots_taken) VALUES
    ('2025-06-23', '08:00:00', '10:00:00', 'Monday morning session',      30, 15),
    ('2025-06-24', '10:00:00', '12:00:00', 'Tuesday mid-morning session', 30,  8),
    ('2025-06-25', '13:00:00', '15:00:00', 'Wednesday afternoon session', 30, 25),
    ('2025-06-26', '08:00:00', '10:00:00', 'Thursday morning session',    30, 30);
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='uniform_orders' AND xtype='U')
CREATE TABLE uniform_orders (
    uniform_id          INT IDENTITY(1,1) PRIMARY KEY,
    enrollment_id       INT           NOT NULL,
    id_sched_id         INT           NULL,
    upper_size          NVARCHAR(5)   NULL,
    lower_size          NVARCHAR(5)   NULL,
    pe_size             NVARCHAR(5)   NULL,
    waist_inches        DECIMAL(5,1)  NULL,
    height_cm           DECIMAL(5,1)  NULL,
    tailor_notes        NVARCHAR(MAX) NULL,
    books_claimed       BIT           NOT NULL DEFAULT 0,
    notebooks_issued    BIT           NOT NULL DEFAULT 0,
    library_card_issued BIT           NOT NULL DEFAULT 0,
    FOREIGN KEY (enrollment_id) REFERENCES enrollments(enrollment_id),
    FOREIGN KEY (id_sched_id)   REFERENCES id_photo_schedules(id_sched_id)
);
GO

-- ──────────────────────────────────────────────
--  DEFAULT ACCOUNTS
--  Passwords are SHA-256 hashed (same as C# code)
--  admin     → Admin@CSF2025
--  registrar → Registrar@2025
--  cashier1  → Cashier@2025
-- ──────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM users WHERE username = 'admin')
BEGIN
    INSERT INTO users (username, password, full_name, role) VALUES
    ('admin', '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2', 'System Administrator', 'Admin');
END
GO

IF NOT EXISTS (SELECT 1 FROM users WHERE username = 'registrar')
BEGIN
    INSERT INTO users (username, password, full_name, role) VALUES
    ('registrar', '7f2689caeaf33345f39230bd10eadc1b845afbc40314ed9fc75b6d9c6b1c532c', 'Head Registrar', 'Registrar');
END
GO

IF NOT EXISTS (SELECT 1 FROM users WHERE username = 'cashier1')
BEGIN
    INSERT INTO users (username, password, full_name, role) VALUES
    ('cashier1', '17f6ac95a64ce52e0a827f824a7b73c324b2c9a1801e59089fa77f1b3463c0f2', 'Cashier On Duty', 'Cashier');
END
GO

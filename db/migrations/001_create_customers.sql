CREATE TABLE customers (
    id INT PRIMARY KEY,
    name NVARCHAR(200) NOT NULL,
    status NVARCHAR(20) NOT NULL,
    legacy_status NVARCHAR(20) NULL
);

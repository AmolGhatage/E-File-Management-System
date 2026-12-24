INSERT INTO Roles
(
    Id,
    Name,
    Description,
    CreatedOn,
    IsDeleted
)
VALUES
(
    NEWID(),
    'Admin',
    'System Administrator',
    GETDATE(),
    0
);
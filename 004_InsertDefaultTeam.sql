INSERT INTO Teams
(
    Id,
    TeamName,
    Description,
    CreatedOn,
    IsDeleted
)
VALUES
(
    NEWID(),
    'Default Team',
    'Default Team',
    GETDATE(),
    0
);
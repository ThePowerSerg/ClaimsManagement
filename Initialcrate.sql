USE ClaimsManagement;
GO

INSERT INTO dbo.Claims
    (ClaimantName, Description, Amount, Status)
VALUES
    ('John Smith', 'Property damage', 4500, 'Pending'),
    ('Jane Doe', 'Vehicle damage', 7250, 'Approved'),
    ('Robert Jones', 'Water damage', 3200, 'Pending'),
    ('Mary Brown', 'Fire damage', 12500, 'Rejected'),
    ('David Wilson', 'Commercial property', 8900, 'Pending');
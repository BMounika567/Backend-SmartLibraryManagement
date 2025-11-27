-- Update IsReturned flag for all records that have a ReturnDate but IsReturned is still false
UPDATE BookIssues
SET IsReturned = 1
WHERE ReturnDate IS NOT NULL AND IsReturned = 0;

-- Verify the update
SELECT COUNT(*) as UpdatedRecords
FROM BookIssues
WHERE ReturnDate IS NOT NULL AND IsReturned = 1;

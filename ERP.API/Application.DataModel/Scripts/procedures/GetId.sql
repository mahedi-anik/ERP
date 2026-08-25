CREATE PROCEDURE dbo.GetID 
	@ObjectID varchar(255), 
	@ItemID varchar(255), 
	@IDForYear int = NULL,
	@IDForMonth int = NULL, 
	@IDForDate int = NULL, 
	@BlockLength int = 0,
	@NewID int output
AS
	SET NOCOUNT ON;

	--Generate Sequence daily
	IF @IDForDate IS NOT NULL
	  BEGIN
		--Current ID
		SELECT @NewID = CurrentID FROM GlobalIDs
		WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForDate = @IDForDate AND IDForMonth IS NULL AND IDForYear IS NULL 

		--If not exist Set NewID=1 and Save in table
		IF @NewID IS NULL
	      BEGIN
			SET @NewID = 1
			SET @BlockLength = @NewID + @BlockLength
			INSERT INTO GlobalIDs(Id,ObjectID, ItemID, IDForYear, IDForMonth, IDForDate, CurrentID)
			VALUES(NewId(),@ObjectID, @ItemID, @IDForYear, @IDForMonth, @IDForDate, @BlockLength)
		  END
		ELSE
	      BEGIN
			UPDATE GlobalIDs SET CurrentID = CurrentID + @BlockLength
			WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForDate = @IDForDate AND IDForMonth IS NULL AND IDForYear IS NULL 
		  END

		SET NOCOUNT OFF;
		--RETURN
	  END

	--Generate Squence Monthly
	IF @IDForMonth IS NOT NULL
	  BEGIN
		SELECT @NewID = CurrentID FROM GlobalIDs
		WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForMonth = @IDForMonth AND IDForDate IS NULL AND IDForYear IS NULL 
		
		--If not exist Set NewID=1 and Save in table
		IF @NewID IS NULL
	      BEGIN
			SET @NewID = 1
			SET @BlockLength = @NewID + @BlockLength
			INSERT INTO GlobalIDs(Id,ObjectID, ItemID, IDForYear, IDForMonth, IDForDate, CurrentID)
			VALUES(NewId(),@ObjectID, @ItemID, @IDForYear, @IDForMonth, @IDForDate, @BlockLength)
		  END
		ELSE
	      BEGIN
			UPDATE GlobalIDs SET CurrentID = CurrentID + @BlockLength
			WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForMonth = @IDForMonth AND IDForDate IS NULL AND IDForYear IS NULL 
		  END

		SET NOCOUNT OFF;
		--RETURN
	  END
	
	--Generate Squence Yearly
	IF @IDForYear IS NOT NULL
	  BEGIN
		SELECT @NewID = CurrentID FROM GlobalIDs
		WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForYear = @IDForYear AND IDForDate IS NULL AND IDForMonth IS NULL 

		--If not exist Set NewID=1 and Save in table
		IF @NewID IS NULL
	      BEGIN
			SET @NewID = 1
			SET @BlockLength = @NewID + @BlockLength
			INSERT INTO GlobalIDs(Id,ObjectID, ItemID, IDForYear, IDForMonth, IDForDate, CurrentID)
			VALUES(NewId(),@ObjectID, @ItemID, @IDForYear, @IDForMonth, @IDForDate, @BlockLength)
		  END
		ELSE
	      BEGIN
			UPDATE GlobalIDs SET CurrentID = CurrentID + @BlockLength
			WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForYear = @IDForYear AND IDForDate IS NULL AND IDForMonth IS NULL 
		  END

		SET NOCOUNT OFF;
		--RETURN
	  END
	
	--Generate Squence
	IF @IDForDate IS NULL AND @IDForMonth IS NULL AND @IDForYear IS NULL
	  BEGIN
		SELECT @NewID = CurrentID FROM GlobalIDs 
		WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForDate IS NULL AND IDForMonth IS NULL AND IDForYear IS NULL

		--If not exist Set NewID=1 and Save in table
		IF @NewID IS NULL
		  BEGIN
			SET @NewID = 1
			SET @BlockLength = @NewID + @BlockLength
			INSERT INTO GlobalIDs(Id,ObjectID, ItemID, IDForYear, IDForMonth, IDForDate, CurrentID)
			VALUES(NewId(),@ObjectID, @ItemID, @IDForYear, @IDForMonth, @IDForDate, @BlockLength)
		  END
		ELSE
		  BEGIN
			UPDATE GlobalIDs SET CurrentID = CurrentID + @BlockLength
			WHERE ObjectID = @ObjectID AND ItemID = @ItemID AND IDForDate IS NULL AND IDForMonth IS NULL AND IDForYear IS NULL
		  END

		SET NOCOUNT OFF;
		--RETURN
	  END

    SELECT @NewID AS Column1

GO
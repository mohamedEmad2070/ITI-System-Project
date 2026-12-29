USE [ITISystem];
GO

CREATE OR ALTER PROCEDURE dbo.sp_Question_CreateWithChoices
    @course_id INT,
    @question_text NVARCHAR(MAX),
    @question_type VARCHAR(10),
    @default_mark DECIMAL(9,2),
    @difficulty_level VARCHAR(10),
    @choice1 NVARCHAR(1000),
    @choice2 NVARCHAR(1000),
    @choice3 NVARCHAR(1000) = NULL,
    @choice4 NVARCHAR(1000) = NULL,
    @correct_choice_index TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ExpectedChoices INT;
    DECLARE @QuestionID INT;
    DECLARE @Correct BIT;

    SET @ExpectedChoices =
        CASE
            WHEN @question_type = 'MCQ' THEN 4
            WHEN @question_type = 'TrueFalse' THEN 2
            ELSE 0
        END;

    IF @ExpectedChoices = 0
        THROW 60101, 'Invalid question type.', 1;

    IF @question_text IS NULL OR LEN(LTRIM(RTRIM(@question_text))) = 0
        THROW 60102, 'Question text is required.', 1;

    IF @default_mark <= 0
        THROW 60103, 'Invalid mark.', 1;

    IF @difficulty_level NOT IN ('Easy', 'Medium', 'Hard')
        THROW 60104, 'Invalid difficulty.', 1;

    IF @choice1 IS NULL OR LTRIM(RTRIM(@choice1)) = ''
       OR @choice2 IS NULL OR LTRIM(RTRIM(@choice2)) = ''
        THROW 60105, 'First two choices are required.', 1;

    IF @ExpectedChoices = 4
       AND (@choice3 IS NULL OR LTRIM(RTRIM(@choice3)) = ''
         OR @choice4 IS NULL OR LTRIM(RTRIM(@choice4)) = '')
        THROW 60106, 'MCQ requires four choices.', 1;

    IF @ExpectedChoices = 2
       AND (@choice3 IS NOT NULL OR @choice4 IS NOT NULL)
        THROW 60107, 'TrueFalse requires two choices.', 1;

    IF @correct_choice_index < 1
       OR @correct_choice_index > @ExpectedChoices
        THROW 60108, 'Invalid correct choice index.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Insert question
        INSERT INTO dbo.Question
        (
            course_id,
            question_text,
            question_type,
            default_mark,
            difficulty_level
        )
        VALUES
        (
            @course_id,
            @question_text,
            @question_type,
            @default_mark,
            @difficulty_level
        );

        SET @QuestionID = CONVERT(INT, SCOPE_IDENTITY());

        -- Insert first choice
        SET @Correct = CASE WHEN @correct_choice_index = 1 THEN 1 ELSE 0 END;

        EXEC dbo.usp_Choice_Insert
            @question_id = @QuestionID,
            @choice_text = @choice1,
            @is_correct = @Correct;

        -- Insert second choice
        SET @Correct = CASE WHEN @correct_choice_index = 2 THEN 1 ELSE 0 END;

        EXEC dbo.usp_Choice_Insert
            @question_id = @QuestionID,
            @choice_text = @choice2,
            @is_correct = @Correct;

        IF @ExpectedChoices = 4
        BEGIN
            SET @Correct = CASE WHEN @correct_choice_index = 3 THEN 1 ELSE 0 END;

            EXEC dbo.usp_Choice_Insert
                @question_id = @QuestionID,
                @choice_text = @choice3,
                @is_correct = @Correct;

            SET @Correct = CASE WHEN @correct_choice_index = 4 THEN 1 ELSE 0 END;

            EXEC dbo.usp_Choice_Insert
                @question_id = @QuestionID,
                @choice_text = @choice4,
                @is_correct = @Correct;
        END;

        COMMIT TRANSACTION;

        SELECT @QuestionID AS question_id;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
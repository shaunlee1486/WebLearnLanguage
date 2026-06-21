namespace YK.Domain.Enums;

public enum WordStatus
{
    NotLearned = 0,
    Learning = 1,
    Learned = 2,
    Known = 3
}

public enum ReviewMode
{
    Flashcard = 0,
    Quiz = 1,
    TypeAnswer = 2
}

public enum TypeAnswerSubMode
{
    WordToVi = 0,
    ViToWord = 1,
    SoundOrIpaToWord = 2
}

public enum QuestionType
{
    Word = 0,
    Grammar = 1,
    SentenceStructure = 2
}

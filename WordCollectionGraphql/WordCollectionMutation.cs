using GraphQL;
using GraphQL.Types;
using WQUIAPI.Entites;
using WQUIAPI.Reopsitories;
using WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

namespace WQUIAPI.WordCollectionGraphql;

public class WordCollectionMutation : ObjectGraphType<object>
{
    public WordCollectionMutation(WordCollectionRepository wordCollectionRepository)
    {
        Field<WordCollectionType>("createWordCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "name" },
                new QueryArgument<StringGraphType> { Name = "description" },
                new QueryArgument<StringGraphType> { Name = "parentId" },
                new QueryArgument<StringGraphType> { Name = "color", DefaultValue = "#a5b4fc" },
                new QueryArgument<ListGraphType<WordInputType>> { Name = "wordsList" }
            ))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var inputName = context.GetArgument<string>("name");
                var inputDescription = context.GetArgument<string>("description");
                var inputParentId = context.GetArgument<string>("parentId");
                var inputColor = context.GetArgument<string>("color");
                var inputWordsList = context.GetArgument<List<Word>>("wordsList");
        
                WordCollection wordCollection = new WordCollection
                {
                    Name = inputName,
                    Description = inputDescription,
                    ParentId = inputParentId,
                    Color = inputColor,
                    WordsList = inputWordsList ?? new List<Word>()
                };
                return await wordCollectionRepository.CreateAsync(wordCollection);
            });
        
        Field<WordCollectionType>("updateWordCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "id" },
                new QueryArgument<StringGraphType> { Name = "name" },
                new QueryArgument<StringGraphType> { Name = "description" },
                new QueryArgument<StringGraphType> { Name = "parentId" },
                new QueryArgument<StringGraphType> { Name = "color", DefaultValue = "#a5b4fc" }))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var id = context.GetArgument<string>("id");
                var inputName = context.GetArgument<string>("name");
                var inputDescription = context.GetArgument<string>("description");
                var inputParentId = context.GetArgument<string>("parentId");
                var inputColor = context.GetArgument<string>("color");

                WordCollection wordCollection = new WordCollection
                {
                    Name = inputName,
                    Description = inputDescription,
                    ParentId = inputParentId,
                    Color = inputColor
                };
                return await wordCollectionRepository.UpdateCollectionAsync(id, wordCollection);
            });
        
        Field<bool>("removeWordCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "id" }))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var id = context.GetArgument<string>("id");

                return await wordCollectionRepository.RemoveCollectionAsync(id);
            });
        
        Field<WordCollectionType>("addWordsToCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "collectionId" },
                new QueryArgument<NonNullGraphType<ListGraphType<WordInputType>>> { Name = "words" }))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var collectionId = context.GetArgument<string>("collectionId");
                var inputWord = context.GetArgument<List<Word>>("words");  
                
                return await wordCollectionRepository.AddWordsToCollectionAsync(collectionId, inputWord);
            });
        
        Field<WordCollectionType>("removeWordsFromCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "collectionId" },
                new QueryArgument<NonNullGraphType<ListGraphType<StringGraphType>>> { Name = "wordsIds" }))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var collectionId = context.GetArgument<string>("collectionId");
                var inputIds= context.GetArgument<List<string>>("wordsIds");  
                
                return await wordCollectionRepository.RemoveWordsFromCollectionAsync(collectionId, inputIds);
            }); 
        
        Field<WordCollectionType>("updateWordInCollection")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "collectionId" },
                new QueryArgument<NonNullGraphType<ListGraphType<WordInputType>>> { Name = "words" }))
            .ResolveAsync(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Mutation: {Name}");

                var collectionId = context.GetArgument<string>("collectionId");
                var inputWords = context.GetArgument<List<Word>>("word");  
                
                return await wordCollectionRepository.UpdateWordsInCollectionAsync(collectionId, inputWords);
            });
        }
}
using GraphQL;
using GraphQL.Resolvers;
using GraphQL.Types;
using MongoDB.Driver;
using WQUIAPI.Data;
using WQUIAPI.Entites;
using WQUIAPI.Reopsitories;
using WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

namespace WQUIAPI.WordCollectionGraphql;

public class WordsCollectionQuery : ObjectGraphType<object>
{
    
    public WordsCollectionQuery(WordCollectionRepository wordCollectionRepository)
    {
        AddField(new FieldType
        {
            Name = "wordsCollection",
            Type = typeof(ListGraphType<WordCollectionType>),
            Resolver = new FuncFieldResolver<object>(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Query: {Name}");

                var wordCollection = wordCollectionRepository.GetAllAsync();
                return await wordCollection;
            }),
        });
        
        AddField(new FieldType
        {
            Name = "wordsCollectionById",
            Type = typeof(WordCollectionType),
            Arguments = new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "id" }
            ),
            Resolver = new FuncFieldResolver<object>(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Query: {Name}");

                var id = context.GetArgument<string>("id");
                var collection = wordCollectionRepository.GetByIdAsync(id);
                
                return await collection;
                }),
        });

        AddField(new FieldType
        {
            Name = "wordsCollectionByParentId",
            Type = typeof(WordCollectionType),
            Arguments = new QueryArguments(
                new QueryArgument<NonNullGraphType<StringGraphType>> { Name = "parentId" }
            ),
            Resolver = new FuncFieldResolver<object>(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Query: {Name}");

                var id = context.GetArgument<string>("parentId");
                var collection = wordCollectionRepository.GetByParentIdAsync(id);
                
                return await collection;
            }),
        });
        
        AddField(new FieldType
        {
            Name = "getAvailableColorsList",
            Type = typeof(ListGraphType<StringGraphType>),
            Resolver = new FuncFieldResolver<object>(async context =>
            {
                Console.WriteLine($"{DateTime.Now} - Query: {Name}");

                return wordCollectionRepository._colorsList;
            }),
        });
    }
}
using GraphQL.Types;

namespace WQUIAPI.WordCollectionGraphql;


public class WordCollectionSchema : Schema
{
    public WordCollectionSchema(IServiceProvider serviceProvider) : base(serviceProvider)
    {
        Query = serviceProvider.GetRequiredService<WordsCollectionQuery>();
        Mutation = serviceProvider.GetRequiredService<WordCollectionMutation>();
    }
}
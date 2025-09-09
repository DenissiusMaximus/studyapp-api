using GraphQL.Types;
using WQUIAPI.Entites;

namespace WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

public class WordType : ObjectGraphType<Word>
{
    public WordType()
    {
        Field(x => x.Id);
        Field(x => x.Name, nullable: true);
        Field(x => x.Definition, nullable: true);
    }
}
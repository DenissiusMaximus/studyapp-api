using GraphQL.Types;
using WQUIAPI.Entites;

namespace WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

public class WordInputType : InputObjectGraphType<Word>
{
    public WordInputType()
    {
        Name = "WordInput";
        Field<NonNullGraphType<StringGraphType>>("name");
        Field<StringGraphType>("definition");
    }
}
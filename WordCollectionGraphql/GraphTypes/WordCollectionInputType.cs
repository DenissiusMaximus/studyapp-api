using GraphQL.Types;
using WQUIAPI.Entites;

namespace WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

public class WordCollectionInputType : InputObjectGraphType
{
    public WordCollectionInputType()
    {
        Name = "WordCollectionInput";
        Field<NonNullGraphType<StringGraphType>>("name");
        Field<StringGraphType>("description");
        Field<StringGraphType>("parentId");
        Field<StringGraphType>("color");
        Field<ListGraphType<WordType>>("wordsList");
    }
}
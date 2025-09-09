using GraphQL.Types;
using WQUIAPI.Entites;

namespace WQUIAPI.WordCollectionGraphql.WordCollectionTypes;

public class WordCollectionType : ObjectGraphType<WordCollection>
{
    public WordCollectionType()
    {
        Field(x => x.Id);
        Field(x => x.Name, nullable: true);
        Field(x => x.Description, nullable: true);
        Field(x => x.ParentId, nullable: true);
        Field(x => x.Color, nullable: true);
        Field<ListGraphType<WordType>>("wordsList", resolve: context => context.Source.WordsList ?? new List<Word>());
        
    }
}
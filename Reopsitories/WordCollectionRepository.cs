using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using WQUIAPI.Data;
using WQUIAPI.Entites;

namespace WQUIAPI.Reopsitories;

public class WordCollectionRepository
{
    public readonly List<string> _colorsList = new List<string>
    {
        "#a5b4fc",
        "#93c5fd",
        "#6ee7b7",
        "#fde68a",
        "#fca5a5",
        "#d8b4fe",
        "#f9a8d4",
        "#5eead4",
        "#fdba74",
        "#67e8f9"
    };

    private async Task<bool> _canCollectionExist(WordCollection wordCollection)
    {
        if (string.IsNullOrWhiteSpace(wordCollection.Name))
        {
            return false;
        }
        if(wordCollection.ParentId != null)
        {
            try
            {
                var parentCollection = await GetByIdAsync(wordCollection.ParentId);
                if (parentCollection is null)
                {
                    return false; 
                }
            }
            catch
            {
                return false;
            }
            
        }
        if(!_colorsList.Contains(wordCollection.Color) && wordCollection.Color != null)
        {
            return false;
        }

        return true;
    }
    
    private readonly IMongoCollection<WordCollection> _wordCollection;
    
    public WordCollectionRepository(MongoDbSevice mongoDbService)
    {
        _wordCollection = mongoDbService.Database?.GetCollection<WordCollection>("WordsCollection")
            ?? throw new ArgumentNullException(nameof(mongoDbService.Database), "Database is not initialized.");
    }
    
    public async Task<List<WordCollection>> GetAllAsync()
    {
        var collections = await _wordCollection.Find(FilterDefinition<WordCollection>.Empty).ToListAsync();
        return collections ?? throw new Exception("Collections not found.");
    }
    
    public async Task<WordCollection?>? GetByIdAsync(string id)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, id);
        try
        {
            var collection = await _wordCollection.Find(filter).FirstOrDefaultAsync();
            return collection is not null ? collection : null;
        }
        catch (Exception)
        {
            throw new Exception("Collection not found.");
        }
                
    }

    public async Task<WordCollection> CreateAsync(WordCollection wordCollection)
    {
        wordCollection.CreatedAt = DateTime.Now;
        
        if (string.IsNullOrWhiteSpace(wordCollection.Color))
        {
            wordCollection.Color = _colorsList[0];
        }

        if (wordCollection.WordsList is not null)
        {
            foreach (var word in wordCollection.WordsList)
            {
                if (string.IsNullOrEmpty(word.Id))
                {
                    word.Id = ObjectId.GenerateNewId().ToString();
                }
            }
        }
        
        if (!await _canCollectionExist(wordCollection))
        {
            throw new ArgumentException("Invalid word collection data.");
        }

        var findParent = await GetByIdAsync(wordCollection.ParentId);
        if(findParent is null)
        {
            wordCollection.ParentId = null;
        }
        
        await _wordCollection.InsertOneAsync(wordCollection);
        
        return wordCollection;
    }
    
    public async Task<WordCollection> UpdateCollectionAsync(string id, WordCollection updatedCollection)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, id);
        
        var updates = new List<UpdateDefinition<WordCollection>>();
        
        if(!_colorsList.Contains(updatedCollection.Color) && updatedCollection.Color != null)
        {
            updatedCollection.Color = _colorsList[0];
        }
        
        if(!await _canCollectionExist(updatedCollection))
        {
            throw new ArgumentException("Invalid word collection data.");
        }

        if (updatedCollection.Name != null)
        {
            updates.Add(Builders<WordCollection>.Update.Set(wc => wc.Name, updatedCollection.Name));
        }
        if (updatedCollection.Description != null)
        {
            updates.Add(Builders<WordCollection>.Update.Set(wc => wc.Description, updatedCollection.Description));
        }
        if (updatedCollection.ParentId != null)
        {
            updates.Add(Builders<WordCollection>.Update.Set(wc => wc.ParentId, updatedCollection.ParentId));
        }
        if (updatedCollection.Color != null)
        {
            updates.Add(Builders<WordCollection>.Update.Set(wc => wc.Color, updatedCollection.Color));
        }

        
        var update = updates.Count > 0
            ? Builders<WordCollection>.Update.Combine(updates)
            : null;
        
        var result = await _wordCollection.UpdateOneAsync(filter, update);
        
        if (result.ModifiedCount == 0)
        {
            throw new Exception("Update failed. No documents were modified.");
        }

        return await GetByIdAsync(id) ?? throw new Exception("Updated collection not found.");
    }
    
    public async Task<bool> RemoveCollectionAsync(string id)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, id);
        var result = await _wordCollection.DeleteOneAsync(filter);
        
        return result.DeletedCount > 0;
    }
    
    public async Task<WordCollection?>? GetByParentIdAsync(string parentId)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.ParentId, parentId);
        try
        {
            var collection = await _wordCollection.Find(filter).FirstOrDefaultAsync();
            return collection is not null ? collection : null;
        }
        catch (Exception)
        {
            throw new Exception("Collection not found by parent ID.");
        }
                
    }
    
    public async Task<WordCollection> AddWordsToCollectionAsync(string collectionId, List<Word> words)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, collectionId);
        var update = Builders<WordCollection>.Update.PushEach(wc => wc.WordsList, words);
        
        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word.Id))
            {
                word.Id = ObjectId.GenerateNewId().ToString();
            }
        }
        
        var result = await _wordCollection.UpdateOneAsync(filter, update);
        
        if (result.ModifiedCount == 0)
        {
            throw new Exception("No documents were modified. Check if the collection exists.");
        }
        
        return await GetByIdAsync(collectionId) ?? throw new Exception("Updated collection not found.");
    }
    
    public async Task<WordCollection> RemoveWordsFromCollectionAsync(string collectionId, List<string> wordIds)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, collectionId);
        var update = Builders<WordCollection>.Update.PullFilter(wc => wc.WordsList, w => wordIds.Contains(w.Id));
        
        var result = await _wordCollection.UpdateOneAsync(filter, update);
        
        if (result.ModifiedCount == 0)
        {
            throw new Exception("No documents were modified. Check if the collection exists.");
        }
        
        return await GetByIdAsync(collectionId) ?? throw new Exception("Updated collection not found.");
    }
    
    public async Task<WordCollection> UpdateWordsInCollectionAsync(string collectionId, List<Word> words)
    {
        var filter = Builders<WordCollection>.Filter.Eq(wc => wc.Id, collectionId);
        
        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word.Id))
            {
                word.Id = ObjectId.GenerateNewId().ToString();
            }
        }
        
        var update = Builders<WordCollection>.Update.Set(wc => wc.WordsList, words);
        
        var result = await _wordCollection.UpdateOneAsync(filter, update);
        
        if (result.ModifiedCount == 0)
        {
            throw new Exception("No documents were modified. Check if the collection exists.");
        }
        
        return await GetByIdAsync(collectionId) ?? throw new Exception("Updated collection not found.");
    }
}
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Entities;
using SearchService.Model;
using SearchService.Services;

namespace SearchService.Data
{
    public static class DbInitializer
    {
        public static async Task InitDb(WebApplication app)
        {
            var db = await DB.InitAsync("SearchDb", MongoClientSettings.FromConnectionString(
                               app.Configuration.GetConnectionString("MongoDbConnection")));

            await DB.Default.Index<Item>()
           .Key(x => x.Make, KeyType.Text).
            Key(x => x.Model, KeyType.Text).
            Key(x => x.Color, KeyType.Text).CreateAsync();


            using var scope = app.Services.CreateScope();

            var client = scope.ServiceProvider.GetService<AuctionSvcHttpClient>();

            var items = await client.GetItemsForSearchDb();

            if (items.Count > 0) await DB.Default.SaveAsync(items);
        }
    }
}

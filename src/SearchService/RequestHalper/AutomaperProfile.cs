using AutoMapper;
using Contracts;
using SearchService.Model;

namespace SearchService.RequestHalper
{
    public class AutomaperProfile:Profile
    {
        public AutomaperProfile()
        {
            CreateMap<AuctionCreated,Item>();
            CreateMap<AuctionUpdated,Item>();
        }
    }
}

namespace ArsenalPlayerApi.Repositories;

using ArsenalPlayerApi.Model;


public interface IArsenalPlayerRepository
{
    List<ArsenalPlayer> GetAll();
    ArsenalPlayer? GetById(string id);
    void Add(ArsenalPlayer arsenalPLayer);


    bool Delete(string id);
    bool Edit(string id, ArsenalPlayer updated);

}
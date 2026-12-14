namespace ArsenalPlayerApi.Repositories;

using ArsenalPlayerApi.Model;


public interface IArsenalPlayerRepository
{
    List<ArsenalPLayer> GetAll();
    ArsenalPLayer? GetById(string id);
    void Add(ArsenalPLayer arsenalPLayer);


    bool Delete(string id);
    bool Edit(string id, ArsenalPLayer updated);

}
namespace ArsenalPlayerApi.Services;

using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;

public class ArsenalPlayerService
{
    private readonly IArsenalPlayerRepository _aresnalPlayerRepository;
    public ArsenalPlayerService(IArsenalPlayerRepository arsenalPlayerRepository)
    {
        _aresnalPlayerRepository = arsenalPlayerRepository;
    }

    public IEnumerable<ArsenalPLayer> OfCountry(string country) =>
    _aresnalPlayerRepository.GetAll().Where(a => a.Country == country);

    public ArsenalPLayer? Oldest() =>
    _aresnalPlayerRepository.GetAll().OrderByDescending(a => a.Age).FirstOrDefault();


}
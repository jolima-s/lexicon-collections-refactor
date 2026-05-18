using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Interfaces;

namespace LexiconCollectionsRefactor.Services
{
    public class GarageHandler : IGarageHandler<Vehicle>
    {
        private Garage<Vehicle>? _garage;
        private FileRepository<Vehicle> _fileRepository = new FileRepository<Vehicle>();

        void IGarageHandler<Vehicle>.Create(string name, int capacity) 
            => _garage = new Garage<Vehicle>(name, capacity);

        IEnumerable<Vehicle> IGarageHandler<Vehicle>.Filter()
        {
            throw new NotImplementedException();
        }

        IEnumerable<Vehicle> IGarageHandler<Vehicle>.GetAll()
        {
            throw new NotImplementedException();
        }

        IEnumerable<Vehicle> IGarageHandler<Vehicle>.GetByType()
        {
            throw new NotImplementedException();
        }

        bool IGarageHandler<Vehicle>.ParkVehicle(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }

        void IGarageHandler<Vehicle>.Populate()
        {
            throw new NotImplementedException();
        }

        bool IGarageHandler<Vehicle>.RemoveVehicle(string registrationNumber)
        {
            throw new NotImplementedException();
        }
    }
}

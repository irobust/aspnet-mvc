using WebAPIDemo.Models;

namespace WebAPIDemo.Repositories
{
    public interface IValueRepository
    {
        public IList<Value> getValues();
    }
}

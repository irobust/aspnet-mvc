using WebAPIDemo.Models;

namespace WebAPIDemo.Repositories
{
    public class ValueRepository : IValueRepository
    {
        public IList<Value> getValues()
        {
            return new List<Value>
            {
                new Value() { name= "test1", type="text", text="Test 1"},
                new Value() { name= "test2", type="text", text="Test 2"},
                new Value() { name= "test3", type="text", text="Test 3"},
                new Value() { name= "test4", type="text", text="Test 4"},
                new Value() { name= "test5", type="text", text="Test 5"}
            };
        }
    }
}

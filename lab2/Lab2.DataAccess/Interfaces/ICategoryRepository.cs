namespace Lab2.DataAccess.Interfaces;

public interface ICategoryRepository
{
    IEnumerable<Category> GetAll();
}

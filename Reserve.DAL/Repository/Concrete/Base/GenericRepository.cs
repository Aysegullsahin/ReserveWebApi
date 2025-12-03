using Microsoft.EntityFrameworkCore;
using Reservation.DAL.Context;
using Reservation.DAL.Repository.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using System.Linq.Expressions;
using System.Net;

namespace Reservation.DAL.Repository.Concrete.Base
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        #region CRUD
        public async Task<DataResult<TEntity>> CrudAsync(TEntity entity, EntityStateEnum entityState)
        {
            var result = new DataResult<TEntity>();

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (entityState == EntityStateEnum.Insert)
                    await _dbSet.AddAsync(entity);
                else if (entityState == EntityStateEnum.Update)
                {
                    entity.UpdatedDate = DateTime.UtcNow;
                    _dbSet.Update(entity);

                }
                else if (entityState == EntityStateEnum.Delete)
                {
                    entity.DeletedDate = DateTime.UtcNow;
                    entity.IsDeleted = true;
                    _dbSet.Update(entity);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                result.StatusCode = HttpStatusCode.OK;
                result.Data = entity;
            }
            catch (HttpRequestException ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = (HttpStatusCode)ex.StatusCode;
                result.Message = ex.Message;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = HttpStatusCode.Conflict;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = HttpStatusCode.InternalServerError;
                result.Message = ex.Message;
            }

            return result;
        }

        #endregion

   
        public async Task<DataResult<TEntity>> GetByIdAsync(int id)
        {
            DataResult<TEntity> response = new();
            try
            {
                var entity = await _dbSet.Where(x=>  x.Id == id && !x.IsDeleted && x.IsActive).FirstOrDefaultAsync();
                response.Data = entity;
                response.StatusCode = entity == null ? HttpStatusCode.NotFound : HttpStatusCode.OK; 
                response.Message = entity == null ? "No record found" : "";
            }
            catch (HttpRequestException ex)
            {
                response.StatusCode = (HttpStatusCode)ex.StatusCode;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return response;
        }

        public virtual async Task<DataResult<TEntity>> GetByAsync(Expression<Func<TEntity, bool>> filter = null)
        {
            DataResult<TEntity> response = new();
            try
            {
                var entity = filter == null
                         ? await _dbSet.Where(x => !x.IsDeleted && x.IsActive).FirstOrDefaultAsync()
                         : await _dbSet.Where(filter).FirstOrDefaultAsync();
                response.Data = entity;
                response.StatusCode = response.Data == null ? HttpStatusCode.NotFound : HttpStatusCode.OK; 
                response.Message = response.Data == null ? "No record found" : "";
            }
            catch (HttpRequestException ex)
            {
                response.StatusCode = (HttpStatusCode)ex.StatusCode;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return response;
        }

        public virtual async Task<DataResult<TResult>> GetByAsync<TResult>(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null)
        {
            DataResult<TResult> response = new();
            try
            {
                IQueryable<TEntity> query = _dbSet;
                if (filter != null)
                    query = query.Where(filter);

                if (selector != null)
                {
                    var entity = await query.Select(selector).ToListAsync(); 
                    response.Data = entity.Cast<TResult>().FirstOrDefault();
                    response.StatusCode = response.Data == null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
                    response.Message = response.Data == null ? "No record found" : "";
                }
                else
                {
                    var entity = await query.ToListAsync();
                    response.Data = entity.Cast<TResult>().FirstOrDefault();
                    response.StatusCode = response.Data == null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
                    response.Message = response.Data == null ? "No record found" : "";
                }
             
            }
            catch (HttpRequestException ex)
            {
                response.StatusCode = (HttpStatusCode)ex.StatusCode;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return response;
        }

        public virtual async Task<DataResult<TResult>> GetListAsync<TResult>(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null) 
        {
            DataResult<TResult> response = new();
            try
            {
                IQueryable<TEntity> query = _dbSet;
                if (filter != null)
                    query = query.Where(filter);

                if (selector != null)
                {
                    var entity = await query.Select(selector).Cast<TResult>().ToListAsync();
                    response.ListData = entity;
                    response.StatusCode = response.ListData == null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
                    response.Message = response.ListData == null ? "No record found" : "";
                }
                else
                {
                    var entity = await query.Cast<TResult>().ToListAsync();
                    response.ListData = entity;
                    response.StatusCode = response.Data == null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
                    response.Message = response.Data == null ? "No record found" : "";
                }
             
            }
            catch (HttpRequestException ex)
            {
                response.StatusCode = (HttpStatusCode)ex.StatusCode;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return response;
        }

        public virtual async Task<DataResult<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filter = null)
        {
            DataResult<TEntity> response = new();
            try
            {
                var entity = filter == null
                         ? await _dbSet.Where(x => !x.IsDeleted && x.IsActive).ToListAsync()
                         : await _dbSet.Where(filter).ToListAsync();
                response.ListData = entity;
                response.StatusCode = response.Data == null ? HttpStatusCode.NotFound : HttpStatusCode.OK;
                response.Message = response.Data == null ? "No record found" : "";
            }
            catch (HttpRequestException ex)
            {
                response.StatusCode = (HttpStatusCode)ex.StatusCode;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
            }
            return response;
        }     
    }
}

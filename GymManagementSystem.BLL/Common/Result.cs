using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Common
{
    public record Result<TEntity>(bool isSuccess, ResultType ResultType, string? errorMessage = null, TEntity? value = default)
    {
        public static Result<TEntity?> Ok() => new Result<TEntity?>(true, ResultType.ok);
        public static Result<TEntity?> Ok(TEntity entity) => new Result<TEntity?>(true, ResultType.ok, value: entity);
        public static Result<TEntity?> ValidationError(string errorMessage) => new Result<TEntity?>(false, ResultType.Validationfield, errorMessage: errorMessage);
        public static Result<TEntity?> NotFound(string errorMessage) => new Result<TEntity?>(false, ResultType.notfound, errorMessage: errorMessage);
        public static Result<TEntity?> Fail(string errorMessage,ResultType resultType = ResultType.conflict) => new Result<TEntity?>(false, resultType, errorMessage: errorMessage);


    }
}

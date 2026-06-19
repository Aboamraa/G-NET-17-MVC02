using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Common
{
    public record Result(bool isSuccess, ResultType ResultType, string? message = null)
    {
        public static Result Ok(string? message = default) => new Result(true, ResultType.ok, message: message);
        public static Result ValidationError(string errorMessage) => new Result(false, ResultType.Validationfield, message: errorMessage);
        public static Result NotFound(string errorMessage) => new Result(false, ResultType.notfound, message: errorMessage);
        public static Result Fail(string errorMessage, ResultType resultType = ResultType.conflict) => new Result(false, resultType, message: errorMessage);


    }

    public record Result<TEntity>(bool isSuccess, ResultType ResultType, string? message = null, TEntity? entity = default)
    {
        public static Result<TEntity> Ok(TEntity value, string? message = default) => new Result<TEntity>(true, ResultType.ok, entity: value, message: message);
        public static Result<TEntity> ValidationError(string errorMessage, TEntity? value = default) => new Result<TEntity>(false, ResultType.Validationfield, message: errorMessage, entity: value);
        public static Result<TEntity> NotFound(string errorMessage, TEntity? value = default) => new Result<TEntity>(false, ResultType.notfound, message: errorMessage, entity: value);
        public static Result<TEntity> Fail(string errorMessage, TEntity? value = default, ResultType resultType = ResultType.conflict) => new Result<TEntity>(false, resultType, message: errorMessage, entity: value);

    }
}

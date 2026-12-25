using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Models
{
    public record Reply(bool IsSuccess, IEnumerable<string>? Errors = null)
    {
        public static Reply Success() => new(true);
        public static Reply Fail() => new(false);
        public static Reply Fail(string error) => new(false, [error]);
        public static Reply Fail(IEnumerable<string> errors) => new(false, errors);
    }

    public record Reply<TData>(bool IsSuccess, TData? Data = null, IEnumerable<string>? Errors = null) : Reply(IsSuccess, Errors) where TData : class
    {
        public static Reply<TData> Success(TData? data = null) => new(true, data);
        public static Reply<TData> Fail(TData? data = null) => new(false, data);
        public static Reply<TData> Fail(string error, TData? data = null) => new(false, data, [error]);
        public static Reply<TData> Fail(IEnumerable<string> errors, TData? data = null) => new(false, data, errors);
    }
}

using System;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

namespace Gravinium.Methode.API

{
    public static class ComponentMembers
    {
        public static Func<Component, T> Get<T>(Type type, string name)
        {
            var component = Expression.Parameter(typeof(Component), "component");
            var value = FindMember(type, name, component);

            if (value == null || !typeof(T).IsAssignableFrom(value.Type)) return null;

            return Expression.Lambda<Func<Component, T>>(Expression.Convert(value, typeof(T)), component).Compile();
        }

        public static Func<Component, bool> EnumEquals(Type type, string name, string enumName)
        {
            var component = Expression.Parameter(typeof(Component), "component");
            var value = FindMember(type, name, component);

            if (value == null || !value.Type.IsEnum || !Enum.IsDefined(value.Type, enumName)) return null;

            var expected = Enum.Parse(value.Type, enumName);
            var comparison = Expression.Equal(value, Expression.Constant(expected, value.Type));

            return Expression.Lambda<Func<Component, bool>>(comparison, component).Compile();
        }

        private static Expression FindMember(Type type, string name, ParameterExpression component)
        {
            if (type == null || !typeof(Component).IsAssignableFrom(type)) return null;

            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            var instance = Expression.Convert(component, type);

            var field = type.GetField(name, flags);
            if (field != null) return Expression.Field(instance, field);

            var property = type.GetProperty(name, flags);
            if (property?.GetGetMethod() == null || property.GetIndexParameters().Length != 0) return null;

            return Expression.Property(instance, property);
        }
    }
}
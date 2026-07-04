using System;
using System.Collections.Generic;

namespace GenericSpecifications_Homework
{
    public interface ISpecification<T>
    {
        bool IsSatisfiedBy(T candidate);
    }

    public class PredicateSpecification<T> : ISpecification<T>
    {
        private readonly Func<T, bool> _predicate;

        public PredicateSpecification(Func<T, bool> predicate)
        {
            _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
        }

        public bool IsSatisfiedBy(T candidate) => _predicate(candidate);
    }

    public class AndSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _left;
        private readonly ISpecification<T> _right;

        public AndSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            _left = left ?? throw new ArgumentNullException(nameof(left));
            _right = right ?? throw new ArgumentNullException(nameof(right));
        }

        public bool IsSatisfiedBy(T candidate) => _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);
    }

    public class OrSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _left;
        private readonly ISpecification<T> _right;

        public OrSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            _left = left ?? throw new ArgumentNullException(nameof(left));
            _right = right ?? throw new ArgumentNullException(nameof(right));
        }

        public bool IsSatisfiedBy(T candidate) => _left.IsSatisfiedBy(candidate) || _right.IsSatisfiedBy(candidate);
    }

    public class NotSpecification<T> : ISpecification<T>
    {
        private readonly ISpecification<T> _inner;

        public NotSpecification(ISpecification<T> inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public bool IsSatisfiedBy(T candidate) => !_inner.IsSatisfiedBy(candidate);
    }


    public static class SpecificationExtensions
    {
        public static ISpecification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
            => new AndSpecification<T>(left, right);

        public static ISpecification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
            => new OrSpecification<T>(left, right);

        public static ISpecification<T> Not<T>(this ISpecification<T> spec)
            => new NotSpecification<T>(spec);
    }


    public static class ISpecification
    {
        public static ISpecification<T> Create<T>(Func<T, bool> predicate)
            => new PredicateSpecification<T>(predicate);

        public static ISpecification<T> AllOf<T>(params ISpecification<T>[] specs)
        {
            if (specs == null || specs.Length == 0)
                throw new ArgumentException("AllOf requires at least one specification.", nameof(specs));

            ISpecification<T> result = specs[0];
            for (int i = 1; i < specs.Length; i++)
            {
                result = result.And(specs[i]);
            }
            return result;
        }

        public static ISpecification<T> AnyOf<T>(params ISpecification<T>[] specs)
        {
            if (specs == null || specs.Length == 0)
                throw new ArgumentException("AnyOf requires at least one specification.", nameof(specs));

            ISpecification<T> result = specs[0];
            for (int i = 1; i < specs.Length; i++)
            {
                result = result.Or(specs[i]);
            }
            return result;
        }
    }

    public static class SpecificationCollectionExtensions
    {
        public static T[] Where<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            int matchCount = 0;
            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    matchCount++;
                }
            }

            var result = new T[matchCount];
            int index = 0;
            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    result[index] = item;
                    index++;
                }
            }

            return result;
        }

        public static bool Any<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool All<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            foreach (var item in source)
            {
                if (!spec.IsSatisfiedBy(item))
                {
                    return false;
                }
            }
            return true;
        }

        public static T FirstOrDefault<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    return item;
                }
            }
            return default;
        }

        public static int Count<T>(this IEnumerable<T> source, ISpecification<T> spec)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (spec == null) throw new ArgumentNullException(nameof(spec));

            int count = 0;
            foreach (var item in source)
            {
                if (spec.IsSatisfiedBy(item))
                {
                    count++;
                }
            }
            return count;
        }
    }

    public class PropertyInRangeSpecification<TEntity, TProperty> : ISpecification<TEntity>
        where TProperty : IComparable<TProperty>
    {
        private readonly Func<TEntity, TProperty> _selector;
        private readonly TProperty _min;
        private readonly TProperty _max;

        public PropertyInRangeSpecification(Func<TEntity, TProperty> selector, TProperty min, TProperty max)
        {
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
            _min = min;
            _max = max;
        }

        public bool IsSatisfiedBy(TEntity candidate)
        {
            var value = _selector(candidate);
            return value.CompareTo(_min) >= 0 && value.CompareTo(_max) <= 0;
        }
    }

    public class PropertyContainsSpecification<TEntity> : ISpecification<TEntity>
    {
        private readonly Func<TEntity, string> _selector;
        private readonly string _term;

        public PropertyContainsSpecification(Func<TEntity, string> selector, string term)
        {
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
            _term = term ?? string.Empty;
        }

        public bool IsSatisfiedBy(TEntity candidate)
        {
            var value = _selector(candidate);
            if (value == null) return false;
            return value.IndexOf(_term, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }

    public class HasAnySpecification<TEntity, TItem> : ISpecification<TEntity>
    {
        private readonly ISpecification<TItem> _itemSpec;
        private readonly Func<TEntity, IEnumerable<TItem>> _selector;

        public HasAnySpecification(ISpecification<TItem> itemSpec, Func<TEntity, IEnumerable<TItem>> selector)
        {
            _itemSpec = itemSpec ?? throw new ArgumentNullException(nameof(itemSpec));
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
        }

        public bool IsSatisfiedBy(TEntity candidate)
        {
            var items = _selector(candidate);
            if (items == null) return false;

            foreach (var item in items)
            {
                if (_itemSpec.IsSatisfiedBy(item))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class HasAllSpecification<TEntity, TItem> : ISpecification<TEntity>
    {
        private readonly ISpecification<TItem> _itemSpec;
        private readonly Func<TEntity, IEnumerable<TItem>> _selector;

        public HasAllSpecification(ISpecification<TItem> itemSpec, Func<TEntity, IEnumerable<TItem>> selector)
        {
            _itemSpec = itemSpec ?? throw new ArgumentNullException(nameof(itemSpec));
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
        }

        public bool IsSatisfiedBy(TEntity candidate)
        {
            var items = _selector(candidate);
            if (items == null) return false;

            bool hasAtLeastOne = false;
            foreach (var item in items)
            {
                hasAtLeastOne = true;
                if (!_itemSpec.IsSatisfiedBy(item))
                {
                    return false;
                }
            }
            return hasAtLeastOne;
        }
    }
}
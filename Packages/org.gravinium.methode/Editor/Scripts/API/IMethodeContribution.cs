using System;
using System.Collections.Generic;

namespace Gravinium.Methode.API
{
    public interface IMethodeContribution { }
    
    public sealed class MethodeRegistration
    {
        private readonly List<IMethodeContribution> _contributions = new();
        
        internal MethodeRegistration() {}

        public void Add(IMethodeContribution contribution)
        {
            if (contribution == null)
                throw new ArgumentNullException(nameof(contribution));
            _contributions.Add(contribution);
        }

        internal IEnumerable<T> GetContributions<T>()
            where T : class, IMethodeContribution
        {
            foreach (var contribution in _contributions)
            {
                if (contribution is T match) yield return match;
            }
        }
    }
}
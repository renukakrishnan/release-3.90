using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;

namespace Nop.Core.Fakes
{
    /// <summary>
    /// A simple session item collection for use in fake HTTP contexts.
    /// Replaces System.Web.SessionState.SessionStateItemCollection which is not available in .NET Core.
    /// </summary>
    public class FakeSessionItemCollection
    {
        private readonly Dictionary<string, object> _items = new Dictionary<string, object>();
        private readonly List<string> _keys = new List<string>();

        public int Count => _items.Count;

        public object this[string name]
        {
            get => _items.ContainsKey(name) ? _items[name] : null;
            set
            {
                if (!_items.ContainsKey(name))
                    _keys.Add(name);
                _items[name] = value;
            }
        }

        public object this[int index]
        {
            get => index >= 0 && index < _keys.Count ? _items[_keys[index]] : null;
            set
            {
                if (index >= 0 && index < _keys.Count)
                    _items[_keys[index]] = value;
            }
        }

        public ICollection Keys => _keys;

        public void Remove(string name)
        {
            _items.Remove(name);
            _keys.Remove(name);
        }

        public IEnumerator GetEnumerator()
        {
            return _items.GetEnumerator();
        }
    }

    public class FakeHttpSessionState : HttpSessionStateBase
    {
        private readonly FakeSessionItemCollection _sessionItems;

        public FakeHttpSessionState(FakeSessionItemCollection sessionItems)
        {
            _sessionItems = sessionItems ?? new FakeSessionItemCollection();
        }

        public new int Count
        {
            get { return _sessionItems.Count; }
        }

        public override object this[string name]
        {
            get { return _sessionItems[name]; }
            set { _sessionItems[name] = value; }
        }

        public bool Exists(string key)
        {
            return _sessionItems[key] != null;
        }

        public new object this[int index]
        {
            get { return _sessionItems[index]; }
            set { _sessionItems[index] = value; }
        }

        public new void Add(string name, object value)
        {
            _sessionItems[name] = value;
        }

        public new IEnumerator GetEnumerator()
        {
            return _sessionItems.GetEnumerator();
        }

        public new void Remove(string name)
        {
            _sessionItems.Remove(name);
        }
    }
}

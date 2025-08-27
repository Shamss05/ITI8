namespace ITI8
{
    public static class Linq
    {
        //1
        public static IEnumerable<T> Where<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            var res = new List<T>();
            foreach (var x in src)
                if (pred(x)) res.Add(x);
            return res;
        }

        //2
        public static IEnumerable<U> Select<T, U>(this IEnumerable<T> src, Func<T, U> sel)
        {
            var res = new List<U>();
            foreach (var x in src) res.Add(sel(x));
            return res;
        }

        //3
        public static T FirstOrDefault<T>(this IEnumerable<T> src)
        {
            foreach (var x in src) return x;
            return default!;
        }

        //4
        public static T FirstOrDefault<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            foreach (var x in src)
                if (pred(x)) return x;
            return default!;
        }

        //5
        public static int Count<T>(this IEnumerable<T> src)
        {
            int c = 0;
            foreach (var i in src) c++;
            return c;
        }

        //6
        public static bool Any<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            foreach (var x in src)
                if (pred(x)) return true;
            return false;
        }

        //7
        public static List<T> ToList<T>(this IEnumerable<T> src)
        {
            var res = new List<T>();
            foreach (var x in src) res.Add(x);
            return res;
        }

        //8
        public static T[] ToArray<T>(this IEnumerable<T> src) => new List<T>(src).ToArray();

        //9
        public static IEnumerable<T> OrderBy<T, K>(this IEnumerable<T> src, Func<T, K> key)
        {
            var list = new List<T>(src);
            list.Sort((a, b) => Comparer<K>.Default.Compare(key(a), key(b)));
            return list;
        }

        //10
        public static IEnumerable<T> OrderByDescending<T, K>(this IEnumerable<T> src, Func<T, K> key)
        {
            var list = new List<T>(src);
            list.Sort((a, b) => Comparer<K>.Default.Compare(key(b), key(a)));
            return list;
        }

        //11
        public static bool All<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            foreach (var x in src)
                if (!pred(x)) return false;
            return true;
        }

        //12
        public static U Aggregate<T, U>(this IEnumerable<T> src, U seed, Func<U, T, U> func)
        {
            var res = seed;
            foreach (var x in src) res = func(res, x);
            return res;
        }

        //13
        public static IEnumerable<T> Distinct<T>(this IEnumerable<T> src)
        {
            var seen = new HashSet<T>();
            var res = new List<T>();
            foreach (var x in src)
                if (seen.Add(x)) res.Add(x);
            return res;
        }

        //14
        public static IEnumerable<T> Skip<T>(this IEnumerable<T> src, int n)
        {
            var res = new List<T>();
            int s = 0;
            foreach (var x in src)
                if (s++ >= n) res.Add(x);
            return res;
        }

        //15
        public static IEnumerable<T> Take<T>(this IEnumerable<T> src, int n)
        {
            var res = new List<T>();
            int t = 0;
            foreach (var x in src)
            {
                if (t++ < n) res.Add(x);
                else break;
            }
            return res;
        }

        //16
        public static IEnumerable<T> Union<T>(this IEnumerable<T> a, IEnumerable<T> b)
        {
            var seen = new HashSet<T>();
            var res = new List<T>();
            foreach (var x in a) if (seen.Add(x)) res.Add(x);
            foreach (var x in b) if (seen.Add(x)) res.Add(x);
            return res;
        }

        //17
        public static IEnumerable<T> Intersect<T>(this IEnumerable<T> a, IEnumerable<T> b)
        {
            var set = new HashSet<T>(b);
            var added = new HashSet<T>();
            var res = new List<T>();
            foreach (var x in a)
                if (set.Contains(x) && added.Add(x)) res.Add(x);
            return res;
        }

        //18
        public static IEnumerable<T> Except<T>(this IEnumerable<T> a, IEnumerable<T> b)
        {
            var excl = new HashSet<T>(b);
            var res = new List<T>();
            foreach (var x in a)
                if (!excl.Contains(x)) res.Add(x);
            return res;
        }

        //19
        public static int Sum(this IEnumerable<int> src)
        {
            int s = 0;
            foreach (var x in src) s += x;
            return s;
        }

        //20
        public static double Average(this IEnumerable<int> src)
        {
            int s = 0, c = 0;
            foreach (var x in src) { s += x; c++; }
            return c == 0 ? 0 : (double)s / c;
        }

        //21
        public static T Max<T>(this IEnumerable<T> src) where T : IComparable<T>
        {
            using var e = src.GetEnumerator();
            if (!e.MoveNext()) throw new InvalidOperationException("Empty");
            var m = e.Current;
            while (e.MoveNext())
                if (e.Current.CompareTo(m) > 0) m = e.Current;
            return m;
        }

        //22
        public static T Min<T>(this IEnumerable<T> src) where T : IComparable<T>
        {
            using var e = src.GetEnumerator();
            if (!e.MoveNext()) throw new InvalidOperationException("Empty");
            var m = e.Current;
            while (e.MoveNext())
                if (e.Current.CompareTo(m) < 0) m = e.Current;
            return m;
        }

        //23
        public static T Last<T>(this IEnumerable<T> src)
        {
            T res = default!;
            bool f = false;
            foreach (var x in src) { res = x; f = true; }
            if (!f) throw new InvalidOperationException("Empty");
            return res;
        }

        //24
        public static T LastOrDefault<T>(this IEnumerable<T> src)
        {
            T res = default!;
            foreach (var x in src) res = x;
            return res;
        }

        //25
        public static T Single<T>(this IEnumerable<T> src)
        {
            using var e = src.GetEnumerator();
            if (!e.MoveNext()) throw new InvalidOperationException("Empty");
            var res = e.Current;
            if (e.MoveNext()) throw new InvalidOperationException("More than one");
            return res;
        }

        //26
        public static T SingleOrDefault<T>(this IEnumerable<T> src)
        {
            using var e = src.GetEnumerator();
            if (!e.MoveNext()) return default!;
            var res = e.Current;
            if (e.MoveNext()) throw new InvalidOperationException("More than one");
            return res;
        }

        //27
        public static T ElementAt<T>(this IEnumerable<T> src, int i)
        {
            int idx = 0;
            foreach (var x in src)
                if (idx++ == i) return x;
            throw new ArgumentOutOfRangeException();
        }

        //28
        public static IEnumerable<T> Concat<T>(this IEnumerable<T> a, IEnumerable<T> b)
        {
            var res = new List<T>(a);
            res.AddRange(b);
            return res;
        }

        //29
        public static IEnumerable<T> Reverse<T>(this IEnumerable<T> src)
        {
            var list = new List<T>(src);
            list.Reverse();
            return list;
        }

        //30
        public static IEnumerable<T> DefaultIfEmpty<T>(this IEnumerable<T> src, T def = default!)
        {
            var list = new List<T>(src);
            if (list.Count == 0) list.Add(def);
            return list;
        }

        //31
        public static IEnumerable<U> Zip<T, R, U>(this IEnumerable<T> a, IEnumerable<R> b, Func<T, R, U> sel)
        {
            var res = new List<U>();
            using var e1 = a.GetEnumerator();
            using var e2 = b.GetEnumerator();
            while (e1.MoveNext() && e2.MoveNext()) res.Add(sel(e1.Current, e2.Current));
            return res;
        }

        //32
        public static IEnumerable<U> SelectMany<T, U>(this IEnumerable<T> src, Func<T, IEnumerable<U>> sel)
        {
            var res = new List<U>();
            foreach (var x in src) res.AddRange(sel(x));
            return res;
        }

        //33
        public static IEnumerable<U> Join<T, R, K, U>(this IEnumerable<T> a, IEnumerable<R> b, Func<T, K> keyA, Func<R, K> keyB, Func<T, R, U> sel)
        {
            var res = new List<U>();
            var map = new Dictionary<K, List<R>>();
            foreach (var i in b)
            {
                var k = keyB(i);
                if (!map.ContainsKey(k)) map[k] = new List<R>();
                map[k].Add(i);
            }
            foreach (var o in a)
            {
                var k = keyA(o);
                if (map.ContainsKey(k))
                    foreach (var i in map[k]) res.Add(sel(o, i));
            }
            return res;
        }

        //34
        public static IEnumerable<U> GroupJoin<T, R, K, U>(this IEnumerable<T> a, IEnumerable<R> b, Func<T, K> keyA, Func<R, K> keyB, Func<T, IEnumerable<R>, U> sel)
        {
            var res = new List<U>();
            var map = new Dictionary<K, List<R>>();
            foreach (var i in b)
            {
                var k = keyB(i);
                if (!map.ContainsKey(k)) map[k] = new List<R>();
                map[k].Add(i);
            }
            foreach (var o in a)
            {
                var k = keyA(o);
                res.Add(sel(o, map.ContainsKey(k) ? map[k] : new List<R>()));
            }
            return res;
        }

        //35
        public static IEnumerable<T> ThenBy<T, K>(this IEnumerable<T> src, Func<T, K> key) => src.OrderBy(key);

        //36
        public static IEnumerable<T> ThenByDescending<T, K>(this IEnumerable<T> src, Func<T, K> key) => src.OrderByDescending(key);

        //37
        public static IEnumerable<T> TakeWhile<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            var res = new List<T>();
            foreach (var x in src)
            {
                if (pred(x)) res.Add(x);
                else break;
            }
            return res;
        }

        //38
        public static IEnumerable<T> SkipWhile<T>(this IEnumerable<T> src, Func<T, bool> pred)
        {
            var res = new List<T>();
            bool skip = true;
            foreach (var x in src)
            {
                if (skip && !pred(x)) skip = false;
                if (!skip) res.Add(x);
            }
            return res;
        }

        //39
        public static IEnumerable<U> OfType<U>(this IEnumerable<object> src)
        {
            var res = new List<U>();
            foreach (var x in src)
                if (x is U y) res.Add(y);
            return res;
        }

        //40
        public static IEnumerable<U> Cast<U>(this IEnumerable<object> src)
        {
            var res = new List<U>();
            foreach (var x in src) res.Add((U)x);
            return res;
        }
    }
}

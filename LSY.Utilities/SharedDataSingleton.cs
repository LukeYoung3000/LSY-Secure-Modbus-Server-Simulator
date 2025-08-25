namespace LSY.Utilities
{

    /// <summary>
    /// A thread-safe singleton for sharing an object of type <typeparamref name="T"/> across threads.
    /// </summary>
    /// <remarks>
    /// Notes:<br/>
    /// - The use of <see cref="SharedDataSingleton{T}"/> does not make <typeparamref name="T"/> immutable, only the access to the shared object is thread-safe.<br/>
    /// - For immutable objects like configuration data use records that consistent of primitives and for<br/>
    ///   ImmutableArray&lt;T&gt; or ImmutableList&lt;T&gt; for collections.<br/>
    ///<br/><br/>
    /// Implementation Details:<br/>
    /// - <see cref="Lazy{T}"/> ensures thread-safe lazy initialization.<br/>
    /// - The <c>lock</c> keyword prevents concurrent access when reading/writing the data.<br/>
    /// <br/><br/>
    /// Future Improvements:<br/>
    /// - Implement "SharedDataMultiton"<br/>
    /// - Consider constraining T to an interface (LSY.ISharedData)<br/>
    /// </remarks>
    public sealed class SharedDataSingleton<T>
    {
        // Lazy<T> ensures the singleton is created only once, and only when first accessed.
        private static readonly Lazy<SharedDataSingleton<T>> _instance =
            new Lazy<SharedDataSingleton<T>>(() => new SharedDataSingleton<T>());

        // Lock object to synchronize access to the _data field.
        private readonly object _lock = new object();

        // The actual data stored in the singleton. Access should always be synchronized with _lock.
        private T _data;

        // Private constructor prevents external instantiation.
        private SharedDataSingleton() { }

        /// <summary>
        /// Access the singleton instance.
        /// </summary>
        public static SharedDataSingleton<T> Instance => _instance.Value;

        /// <summary>
        /// Thread-safe getter for the data object.
        /// </summary>
        /// <returns>The current data object of type T.</returns>
        public T Get()
        {
            lock (_lock)
            {
                return _data;
            }
        }

        /// <summary>
        /// Thread-safe setter for the data object.
        /// </summary>
        /// <param name="newData">The new data object of type T to store.</param>
        public void Set(T newData)
        {
            lock (_lock)
            {
                _data = newData;
            }
        }
    }

}


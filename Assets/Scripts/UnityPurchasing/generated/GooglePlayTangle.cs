// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("Yi+1IDrBuzOc9J9d7FMAWcS1/jS1HHhFNxImULnjnfFWnLs9qF0wiosIBgk5iwgDC4sICAm7E+5DQAHUvqG1IUZQl8Argyho7yNoGmme1Uxhk0SMkmtBqOJkwwR6kG6guZDFhTwA/I4SlHOd+oUhlwyQmKdJ1dA7OYsIKzkEDwAjj0GP/gQICAgMCQrU7r4wDr7lcbwDE9DBj5lK6wCcpgz8R0h1wAbiLckaXDNSxiz1H2OQQtTeA0qvDkkqEpJeD1a1QF25ejAC6iXPv+puymvl6UYvwCQA1hA6fZsFv+NIcXlM0VC8JWd2SyGJ8+v0+4npoXD+k5CzpQND/fQIl+DNDdtTw5S7qt2gOOECb85bWDySImqw3FuaP374m5iaOgsKCAkI");
        private static int[] order = new int[] { 2,11,11,12,12,8,11,8,13,9,13,12,13,13,14 };
        private static int key = 9;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}

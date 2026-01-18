using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Sqlsugar.Abstract
{
    /// <summary>
    /// 值对象，与聚合的生命周期无关，没有自己的业务形态，只比较熟悉是否相等
    /// </summary>
    public abstract class ValueObject : Entity
    {
        /// <summary>
        /// 获取它的原子值，这个方法的作用是将值对象的字段输出出来，作为唯一标识来判断两个对象是否相等，
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerable<object> GetAtomicValues();


        /// <summary>
        /// ==判断，因为业务上是值对象，定义EqualOperator来比较==是比较索引指向的地址，在这里无意义
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected static bool EqualOperator(ValueObject left, ValueObject right)
        {
            //判断是否为null取反
            if (ReferenceEquals(left, null) ^ ReferenceEquals(right, null))
            {
                return false;
            }
            return ReferenceEquals(left, null) || left.Equals(right);
        }
        /// <summary>
        /// !=判断
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected static bool NoEqualOperator(ValueObject left, ValueObject right)
        {
            return !EqualOperator(left, right);
        }
        /// <summary>
        /// 重写equals
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            ValueObject other = (ValueObject)obj;
            //实现迭代
            IEnumerator<object> thisvalues = GetAtomicValues().GetEnumerator();
            IEnumerator<object> othervalues = other.GetAtomicValues().GetEnumerator();

            //通过迭代判断是否相等
            while (thisvalues.MoveNext() && othervalues.MoveNext())
            {
                //判断两个对象的引用是否为null，条件取反方向，^1为0,0为1
                if (ReferenceEquals(thisvalues.Current, null) ^ ReferenceEquals(othervalues.Current, null))
                {
                    return false;
                }
                if (thisvalues.Current != null && !thisvalues.Current.Equals(othervalues.Current))
                {
                    return false;
                }

            }

            return !thisvalues.MoveNext() && !othervalues.MoveNext();
        }

        /// <summary>
        /// 通过累加器对值对象属性做二进制^比较，放回hascode
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {

            return GetAtomicValues()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }
    }
}

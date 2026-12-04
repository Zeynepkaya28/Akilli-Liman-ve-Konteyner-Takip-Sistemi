using System.ComponentModel;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>
    /// Ana formdaki tüm modüllerin (ekranların) ortak temel sınıfı.
    /// Ana form bir modülü her gösterdiğinde <see cref="Yenile"/> çağrılır.
    /// </summary>
    public class ModulTemel : XtraUserControl
    {
        /// <summary>Modül başka bir modüle geçiş istediğinde tetiklenir (ör. "uyari", "gemi").</summary>
        public event Action<string> GezinmeIstendi;

        protected void Gezin(string hedef) => GezinmeIstendi?.Invoke(hedef);

        /// <summary>Tasarım zamanında (VS Designer) veritabanına erişmemek için kontrol.</summary>
        protected bool TasarimModu =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public virtual void Yenile() { }
    }
}

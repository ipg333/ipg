using System;
using System.Collections.Generic;

namespace BankManagementSystem
{
    // =================================================================================
    // 5. الفئات والإجراءات الساكنة (Static Classes & Members)
    // - إنشاء فئة ساكنة تحتوي على دوال للتحقق من صحة البيانات.
    // =================================================================================
    public static class BankValidator
    {
        public static bool IsValidAmount(decimal amount)
        {
            return amount > 0;
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length >= 3;
        }
    }

    // =================================================================================
    // 1. التجريد (Abstraction)
    // - إنشاء واجهة تحتوي على عمليات مجردة أساسية.
    // =================================================================================
    public interface ITransaction
    {
        void Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }

    // =================================================================================
    // 4. التفويض والأحداث (Delegates & Events)
    // - تعريف تفويض يستخدم للتبليغ عن حالة معينة.
    // =================================================================================
    public delegate void AccountAlertHandler(string accountId, string message);

    // =================================================================================
    // 1. التجريد (Abstraction)
    // - إنشاء فئة مجردة تطبق الواجهة وتضم خصائص مشتركة ودالة مجردة.
    // =================================================================================
    public abstract class BankAccount : ITransaction
    {
        // 3. التغليف (Encapsulation): جميع الحقول يجب أن تكون خاصة (Private).
        private readonly string _accountId;
        private string _ownerName;
        private decimal _balance;

        // 5. الفئات الساكنة (Static Property): لحساب قيمة إجمالية أو عدد العناصر.
        public static int TotalAccountsCreated { get; private set; } = 0;

        // 4. التفويض والأحداث (Events): استخدام التفويض داخل فئة لإطلاق حدث.
        public event AccountAlertHandler OnLowBalanceAlert;

        // 3. التغليف (Encapsulation): استخدام خصائص للتحكم بالوصول.
        public string OwnerName
        {
            get { return _ownerName; }
            set
            {
                if (BankValidator.IsValidName(value))
                    _ownerName = value;
                else
                    throw new ArgumentException("Invalid owner name.");
            }
        }

        // 3. التغليف: بعض الخصائص للقراءة فقط، مع ضبط قيمها داخلياً (private set).
        public decimal Balance
        {
            get { return _balance; }
            protected set { _balance = value; }
        }

        // 3. التغليف: التأكد أن المعرف الفريد لا يمكن تعديله بعد الإنشاء (استخدام get فقط و readonly).
        public string AccountId
        {
            get { return _accountId; }
        }

        // منشئ الفئة (Constructor)
        protected BankAccount(string ownerName, decimal initialBalance)
        {
            _accountId = "ACC-" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            OwnerName = ownerName;
            Balance = initialBalance;
            TotalAccountsCreated++;
        }

        // تطبيق الواجهة (Interface Implementation)
        public virtual void Deposit(decimal amount)
        {
            if (BankValidator.IsValidAmount(amount))
            {
                Balance += amount;
                Console.WriteLine($"[Success] Deposited ${amount} to {_accountId}. New Balance: ${Balance}");
            }
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (!BankValidator.IsValidAmount(amount)) return false;

            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"[Success] Withdrew ${amount} from {_accountId}. New Balance: ${Balance}");
                
                // 4. الأحداث: إطلاق حدث عند تحقق شرط محدد (الرصيد أقل من 100).
                if (Balance < 100m && OnLowBalanceAlert != null)
                {
                    OnLowBalanceAlert.Invoke(_accountId, "Warning: Balance is below $100!");
                }
                return true;
            }
            
            Console.WriteLine($"[Failed] Insufficient funds in {_accountId} for withdrawal of ${amount}.");
            return false;
        }

        // 1. التجريد: دالة مجردة واحدة على الأقل.
        public abstract void ApplyMonthlyRules();
    }

    // =================================================================================
    // 2. الوراثة (Inheritance) - الفئة الفرعية الأولى
    // =================================================================================
    public class SavingsAccount : BankAccount
    {
        private decimal _interestRate;

        public SavingsAccount(string ownerName, decimal initialBalance, decimal interestRate) 
            : base(ownerName, initialBalance)
        {
            _interestRate = interestRate;
        }

        // 2. تعدد الأشكال (Polymorphism): إعادة تعريف (Override) دالة معينة بطريقتها الخاصة.
        public override void ApplyMonthlyRules()
        {
            decimal interest = Balance * _interestRate;
            Deposit(interest);
            Console.WriteLine($"[Info] Monthly interest of ${interest} added to Savings Account {AccountId}.");
        }
    }

    // =================================================================================
    // 2. الوراثة (Inheritance) - الفئة الفرعية الثانية
    // =================================================================================
    public class CheckingAccount : BankAccount
    {
        private decimal _monthlyFee = 15.0m;

        public CheckingAccount(string ownerName, decimal initialBalance) 
            : base(ownerName, initialBalance) { }

        // 2. تعدد الأشكال: إعادة تعريف (Override) بطريقة مختلفة.
        public override void ApplyMonthlyRules()
        {
            Withdraw(_monthlyFee);
            Console.WriteLine($"[Info] Monthly fee of ${_monthlyFee} deducted from Checking Account {AccountId}.");
        }
    }

    // =================================================================================
    // 2. الوراثة (Inheritance) - الفئة الفرعية الثالثة
    // =================================================================================
    public class VIPAccount : BankAccount
    {
        public VIPAccount(string ownerName, decimal initialBalance) 
            : base(ownerName, initialBalance) { }

        // 2. تعدد الأشكال: حسابات الـ VIP لا يخصم منها رسوم ولها بونص شهري.
        public override void ApplyMonthlyRules()
        {
            Deposit(50.0m); // مكافأة شهرية ثابتة
            Console.WriteLine($"[Info] VIP Monthly bonus of $50 added to VIP Account {AccountId}.");
        }
    }

    // =================================================================================
    // 2. تعدد الأشكال (Polymorphism)
    // - إنشاء فئة أخرى تحتوي على قائمة (List) من الكائنات المشتقة، لإظهار تعدد الأشكال.
    // =================================================================================
    public class BankManager
    {
        private List<BankAccount> _accounts;

        public BankManager()
        {
            _accounts = new List<BankAccount>();
        }

        public void AddAccount(BankAccount account)
        {
            // الاشتراك في الحدث (Subscribing to the Event)
            account.OnLowBalanceAlert += HandleLowBalanceAlert;
            _accounts.Add(account);
            Console.WriteLine($"[Bank] Account created successfully for {account.OwnerName}.");
        }

        // معالج الحدث
        private void HandleLowBalanceAlert(string accountId, string message)
        {
            Console.WriteLine($"\n*** ALERT FOR ACCOUNT {accountId}: {message} ***\n");
        }

        public void ProcessEndOfTheMonth()
        {
            Console.WriteLine("\n--- Starting End of Month Processing (Polymorphism Demonstration) ---");
            
            // المرور على القائمة واستدعاء الدالة المجردة (التي ستنفذ بشكل مختلف حسب نوع الكائن)
            foreach (var acc in _accounts)
            {
                acc.ApplyMonthlyRules();
            }
            
            Console.WriteLine("--- End of Month Processing Completed ---\n");
        }

        public void ShowSystemStats()
        {
            // طباعة الخاصية الساكنة
            Console.WriteLine($"[System] Total bank accounts created in the system: {BankAccount.TotalAccountsCreated}");
        }
    }

    // =================================================================================
    // البرنامج الرئيسي (Main Program)
    // =================================================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("   SYRIAN VIRTUAL UNIVERSITY - OOP SYSTEM  ");
            Console.WriteLine("===========================================\n");

            // إنشاء مدير البنك الذي يحتوي على القائمة
            BankManager manager = new BankManager();

            // إنشاء كائنات من الفئات المشتقة المختلفة
            SavingsAccount acc1 = new SavingsAccount("Ahmad Syrian", 1000m, 0.05m); // فائدة 5%
            CheckingAccount acc2 = new CheckingAccount("Sami Developer", 500m);
            VIPAccount acc3 = new VIPAccount("Khaled Manager", 5000m);

            // إضافة الحسابات إلى البنك
            manager.AddAccount(acc1);
            manager.AddAccount(acc2);
            manager.AddAccount(acc3);

            Console.WriteLine("\n--- Performing Transactions ---");
            
            // عمليات سحب وإيداع لاختبار الشروط والأحداث
            acc1.Deposit(200m);
            
            // هذا السحب سيجعل رصيد سامي أقل من 100، مما سيؤدي إلى إطلاق الحدث (Event)
            acc2.Withdraw(450m); 

            // إظهار تعدد الأشكال (Polymorphism) عملياً
            manager.ProcessEndOfTheMonth();

            // إظهار المتغير الساكن (Static Property)
            manager.ShowSystemStats();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
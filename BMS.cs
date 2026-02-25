using System;

class BankAccount
{
    private double balance;
    public string name;
    public int accno;

    public BankAccount(string n,int a,double b)
    {
        name=n;
        accno=a;
        balance=b;
    }

    public void deposit(double amt)
    {
        if(amt>0)
        balance=balance+amt;
        else
        Console.WriteLine("invalid amount");
    }

    public void withdraw(double amt)
    {
        if(amt<=balance)
        balance=balance-amt;
        else
        Console.WriteLine("not enough balance");
    }

    public void show()
    {
        Console.WriteLine("Name: "+name);
        Console.WriteLine("Account: "+accno);
        Console.WriteLine("Balance: "+balance);
    }
}


class Program
{
    static void Main()
    {
        BankAccount b1=new BankAccount("Saad",101,5000);

        int ch=0;

        while(ch!=4)
        {
            Console.WriteLine("1 deposit");
            Console.WriteLine("2 withdraw");
            Console.WriteLine("3 show");
            Console.WriteLine("4 exit");

            ch=Convert.ToInt32(Console.ReadLine());

            if(ch==1)
            {
                Console.WriteLine("enter amount");
                double a=Convert.ToDouble(Console.ReadLine());
                b1.deposit(a);
            }

            else if(ch==2)
            {
                Console.WriteLine("enter amount");
                double a=Convert.ToDouble(Console.ReadLine());
                b1.withdraw(a);
            }

            else if(ch==3)
            {
                b1.show();
            }
        }
    }
}
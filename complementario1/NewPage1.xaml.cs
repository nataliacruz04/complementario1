namespace complementario1;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		double a, b, c, d;
		a = Convert.ToDouble(Entry1.Text);
		b = Convert.ToDouble(Entry2.Text);
		c = Convert.ToDouble(Entry3.Text);
		d = Convert.ToDouble(Entry4.Text);
        numero1.Text = d.ToString();
        numero2.Text = c.ToString();
        numero3.Text = b.ToString();
        numero4.Text = a.ToString();
        
        
        
      
       
		
    }
}
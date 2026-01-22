A simple utility to test different network addresses to help diagnose network issues. I have used this to help determine if the issue is with my network or the provider.

# Config

Edit the pingConfig.json file to add the addresses you want to ping. The first parameter of each entry is an address and the second is the maximum timeout before a warning is generated. I would suggest ordering them from the most local address to the most remote so ping times should roughly increase.
You can also add the name of a file to log the results when an error is encountered (this can be omitted).

# Running it

Just run the application.

When running it will only display something if there is an error. 

You can toggle this to display all ping results by hitting "S" for show, or " ".

You can display the list of ping targets by pressing "I" for info.

You can quit the applicaton by pressing "Q".

To display these keys press "H" for help.

# Results 

An example line is below:

**3    (3)  2    (4)  11   (14) 21   (15)**

This says that 
- for the first target the ping was 3ms and the average so far was also 3ms. 
- for the second target the ping was 2ms and the average so far was 4ms. 
- for the third target the ping was 11ms and the average so far was 21ms. 
- for the fourth target the ping was 21ms and the average so far was 15ms. 

If one of the values is outside the expected range it will show an "!".

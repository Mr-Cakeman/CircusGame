//Pseudokode til udregning af hype





def atendance_calculator(cittsize, reputation, adverticement):
    
    atendance = citysize * reputation * adverticement * random_atendance_factor

    return atendance


def artist_hyperisk_calculator(artist):
    
    //rist calculator
    risk number = random integer (1-100)

    if risk number < artist risk:
        //Act fail, no hype generated, show ends

    elif risk number = artist risk:
        Almost fail = True

    elif risk number > 90:
        Great preformance = True

    //hype calculator, preformance bonus kan være almost fail eller great preformance, udstyr er ting man har købt til cirkus
    hype generated = artist hype * udstyr bonus * preformance bonus

    return hype generated

//tip rate kommer fra byen
def profit calculator(atendance, ticket price, tip rate, hype generated): 
    
    //ticket money
    ticket money = atendance * ticket price 
    
    //Tips, tip rate kommer fra byen
    Tips = atendance * tip rate * artist hype

    //total profit
    total profit = ticket money + tips

    return total profit

def reputation bouns calculator(hype, reputation):
    
    // ny reputation
    reputation bouns = hype / reputation 
    reputation = reputation + reputation bouns

    return reputation bouns

show: 
    atendance = atendance_calculator(cittsize, reputation, adverticement)
    
    for artist in preforming artists:
        hype generated = artist_hype_calculator(artist)
        totalt hype = totalt hype + hype generated

    profit = profit calculator(atendance, ticket price, tip rate, hype generated)

    ny reputation = reputation bouns calculator(hype generated, reputation)





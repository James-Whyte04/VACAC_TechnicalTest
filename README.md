# VACAC_TechnicalTest


## This is a functional conveyor belt construction tech demo created in Unity 6.0.0.7.0f1

This project is a technical test provided by VACAC, created within a 48-hour timeframe, that showcases a constructable, operating conveyor belt system that transports products around user-created configurations. The key functionalities that can be seen in the source code are:

*   Conveyor belt construction (free-placement, snap-target connections, rotation, height adjustment)
*   Conveyor belt management (speed and placement adjustment)
*   Real-time pathing along a conveyor belt configuration 

Folders containing the code for the conveyor and other systems used in the project can be found in Assets/Scripts

## Demo video
https://drive.google.com/file/d/13aXkGKxnF9OxG7BJP1gghJFCdltf4_2i/view?usp=sharing

## Link to repository
https://github.com/James-Whyte04/VACAC_TechnicalTest

## Known bug
*   Scenario: A product is above a connecting point between two belts and has only just transition onto the second belt
    
    Bug: If the newly transitioned belt is deleted, the product will travel back to the towards the previous belt before falling off, This is due to the OnTriggerEnter method inside the Product class; However, I was unable to resolve this issue before the deadline 
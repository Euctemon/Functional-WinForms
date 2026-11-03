# Functional Windows Forms

This is my little playgoround to work on Windows Form application using f#. I want to following the Model-View-Update pattern with minimal imperative
or object oriented code. The core of the application is some set of entities as one could find in software modelling tools like Enterprise Architect. It
features in-memory SQLite database which communicates with the visual part through Entity Framework.

The main goal is to write an application which would let the user visualize a tree made of entities, with additional information about properties of those
entities and connectors between those entities. I might later add some comparison functionality between cloned branches or other stuff.

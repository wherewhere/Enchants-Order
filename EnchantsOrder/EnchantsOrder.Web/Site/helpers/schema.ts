const initialPenalty = {
    type: "integer",
    description: "The penalty of your item which you want to enchant.",
    minimum: 0
} as const;

export const orderInputSchema = {
    type: "object",
    properties: {
        wantedList: {
            type: "array",
            description: "Enchantments you want to enchant.",
            items: {
                type: "object",
                description: "Information about an enchantment used to enchant an item.",
                properties: {
                    name: {
                        type: "string",
                        description: "The name of this enchantment."
                    },
                    level: {
                        type: "integer",
                        description: "The level of this enchantment.",
                        minimum: 1
                    },
                    weight: {
                        type: "integer",
                        description: "The weight for enchant of this enchantment.",
                        minimum: 1
                    }
                },
                required: ["name", "level", "weight"]
            }
        },
        initialPenalty
    },
    required: ["wantedList"]
} as const;

export const listInputSchema = {
    type: "object",
    properties: {
        item: {
            type: "string",
            description: "Set the item which you want to list enchantments."
        },
        initialPenalty
    },
    required: ["item"]
} as const;

export const orderingResultsSchema = {
    type: "object",
    description: "The result of ordering enchantments, including the penalty, experience levels, and enchantment steps.",
    properties: {
        Penalty: {
            type: "integer",
            description: "The penalty of the item."
        },
        MaxExperience: {
            type: "integer",
            description: "The maximum experience level required during enchanting."
        },
        TotalExperience: {
            type: "integer",
            description: "The total experience levels required during enchanting."
        },
        Steps: {
            type: "array",
            description: "The steps of enchanting.",
            items: {
                type: "array",
                description: "The enchantments in this step.",
                items: {
                    type: "object",
                    description: "Information about an enchantment used to enchant an item.",
                    properties: {
                        Name: {
                            type: "string",
                            description: "The name of this enchantment."
                        },
                        Level: {
                            type: "integer",
                            description: "The level of this enchantment."
                        },
                        Weight: {
                            type: "integer",
                            description: "The weight for enchant of this enchantment."
                        },
                        Experience: {
                            type: "integer",
                            description: "The experience level required by the enchantment, equal to Level multiplied by Weight."
                        }
                    },
                    required: ["Name", "Level", "Weight", "Experience"]
                }
            }
        },
        IsTooExpensive: {
            type: "boolean",
            description: "Whether the maximum experience level exceeds 39."
        },
        IsTooManyPenalty: {
            type: "boolean",
            description: "Whether the item's penalty exceeds 6, preventing further enchanting."
        }
    },
    required: ["Penalty", "MaxExperience", "TotalExperience", "Steps", "IsTooExpensive", "IsTooManyPenalty"]
} as const;

export const enchantmentsSchema = {
    type: "array",
    description: "Enchantment presets available in the current language.",
    items: {
        type: "object",
        description: "An enchantment preset with its supported items and incompatible enchantments.",
        properties: {
            name: {
                type: "string",
                description: "The name of this enchantment."
            },
            level: {
                type: "integer",
                description: "The maximum level of the enchantment."
            },
            weight: {
                type: "integer",
                description: "The weight for enchantment of this enchantment."
            },
            experience: {
                type: "integer",
                description: "The experience level required by this enchantment, equal to level multiplied by weight."
            },
            hidden: {
                type: "boolean",
                description: "Whether this enchantment is hidden."
            },
            items: {
                type: "array",
                description: "The items this enchantment can be applied to.",
                items: { type: "string" }
            },
            incompatible: {
                type: "array",
                description: "The enchantments that cannot be combined with this enchantment.",
                items: { type: "string" }
            }
        },
        required: ["name", "level", "weight", "experience", "items"]
    }
} as const;